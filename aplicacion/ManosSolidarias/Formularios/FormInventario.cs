using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace ManosSolidarias
{
    public class FormInventario : FormBase
    {
        private TabControl pestanas;
        private DataGridView dgvStock;
        private DataGridView dgvLotes;
        private ComboBox cboTipoLote;
        private ComboBox cboCategoriaLote;
        private Label lblLotes;
        private bool cargandoFiltros;
        private ComboBox cboLoteBaja;
        private bool llenandoLotesBaja;
        private string articuloParaBaja;
        private DataGridView dgvPorVencer;
        private DataGridView dgvVencidos;
        private DataGridView dgvBajas;
        private NumericUpDown nudDias;

        private Label lblLote;
        private NumericUpDown nudCantidadBaja;
        private ComboBox cboMotivo;
        private TextBox txtObservacion;
        private Button btnDarDeBaja;

        public FormInventario() : base("Inventario de la sucursal")
        {
            pestanas = new PestanasPlanas();
            pestanas.Location = new Point(20, 60);
            pestanas.Size = new Size(980, 404);
            pestanas.Font = Tema.Fuente;
            pestanas.SelectedIndexChanged += delegate { ActualizarLoteSeleccionado(); };
            Controls.Add(pestanas);

            Button btnActualizar = Tema.BotonSecundario("Actualizar", 120);
            btnActualizar.Height = 30;
            btnActualizar.Font = Tema.FuentePequena;
            btnActualizar.Location = new Point(724, 20);
            btnActualizar.Click += delegate { CargarTodo(); };
            Controls.Add(btnActualizar);

            Button btnExportar = Tema.BotonSecundario("Exportar a Excel", 150);
            btnExportar.Height = 30;
            btnExportar.Font = Tema.FuentePequena;
            btnExportar.Location = new Point(850, 20);
            btnExportar.Click += delegate
            {
                DataGridView[] grillas = { dgvStock, dgvLotes, dgvPorVencer, dgvVencidos, dgvBajas };
                string[] nombres = { "Stock", "Lotes", "PorVencer", "Vencidos", "Bajas" };
                int indice = pestanas.SelectedIndex < 0 ? 0 : pestanas.SelectedIndex;
                Exportador.GrillaAExcel(grillas[indice], "Inventario_" + nombres[indice]);
            };
            Controls.Add(btnExportar);

            dgvStock = AgregarPestana("Stock disponible", 0);
            dgvStock.CellFormatting += ColorearStock;
            // Al elegir un producto en el stock, el panel de baja muestra ese producto y sus lotes.
            dgvStock.SelectionChanged += delegate { ActualizarLoteSeleccionado(); };

            CrearPestanaLotes();

            dgvPorVencer = AgregarPestana("Por vencer", 46);
            dgvPorVencer.CellFormatting += ColorearPorVencer;
            Label lblDias = Tema.Etiqueta("Vencen en los próximos");
            lblDias.Size = new Size(170, 24);
            lblDias.Location = new Point(10, 12);
            pestanas.TabPages[2].Controls.Add(lblDias);
            nudDias = Tema.Numero(70, 0, 365);
            nudDias.Value = 30;
            nudDias.Location = new Point(182, 10);
            pestanas.TabPages[2].Controls.Add(nudDias);
            Label lblDiasTexto = Tema.Etiqueta("días");
            lblDiasTexto.Size = new Size(50, 24);
            lblDiasTexto.Location = new Point(258, 12);
            pestanas.TabPages[2].Controls.Add(lblDiasTexto);
            Button btnVer = Tema.BotonSecundario("Ver", 80);
            btnVer.Location = new Point(320, 6);
            btnVer.Click += delegate { CargarPorVencer(); };
            pestanas.TabPages[2].Controls.Add(btnVer);

            dgvVencidos = AgregarPestana("Vencidos", 0);
            dgvVencidos.DefaultCellStyle.BackColor = Tema.RojoClaro;
            dgvVencidos.AlternatingRowsDefaultCellStyle.BackColor = Tema.RojoClaro;

            dgvBajas = AgregarPestana("Bajas registradas", 0);
            dgvBajas.DataBindingComplete += delegate
            {
                if (dgvBajas.Columns.Contains("Fecha de Baja"))
                {
                    dgvBajas.Columns["Fecha de Baja"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
                }
            };

            // En todas las listas de lotes el número de lote va primero y con un título claro.
            MostrarNumeroDeLote(dgvLotes);
            MostrarNumeroDeLote(dgvPorVencer);
            MostrarNumeroDeLote(dgvVencidos);
            MostrarNumeroDeLote(dgvBajas);

            dgvLotes.SelectionChanged += delegate { ActualizarLoteSeleccionado(); };
            dgvPorVencer.SelectionChanged += delegate { ActualizarLoteSeleccionado(); };
            dgvVencidos.SelectionChanged += delegate { ActualizarLoteSeleccionado(); };

            CrearPanelBaja();
            Load += delegate { CargarTodo(); };

            TerminarDiseno();
        }

        private DataGridView AgregarPestana(string titulo, int espacioArriba)
        {
            TabPage pagina = new TabPage(titulo);
            pagina.BackColor = Color.White;
            DataGridView grilla = Tema.Grilla();
            grilla.Location = new Point(6, 6 + espacioArriba);
            grilla.Size = new Size(958, 356 - espacioArriba);
            pagina.Controls.Add(grilla);
            pestanas.TabPages.Add(pagina);
            return grilla;
        }

        // Pestaña "Lotes": todos los lotes con existencia en la sucursal, con su número, su categoría y su tipo.
        // Desde aquí se puede dar de baja cualquier lote (por ejemplo, frazadas dañadas, que no tienen vencimiento).
        private void CrearPestanaLotes()
        {
            dgvLotes = AgregarPestana("Lotes", 46);
            dgvLotes.CellFormatting += ColorearLotes;
            TabPage pagina = pestanas.TabPages[1];

            Label lblTipo = Tema.Etiqueta("Tipo de lote");
            lblTipo.Size = new Size(92, 24);
            lblTipo.Location = new Point(10, 12);
            pagina.Controls.Add(lblTipo);

            cboTipoLote = Tema.Combo(190);
            cboTipoLote.Items.AddRange(new object[] { "(Todos los tipos)", "Vigente", "Por vencer", "Vencido", "No perecedero" });
            cboTipoLote.SelectedIndex = 0;
            cboTipoLote.Location = new Point(104, 10);
            cboTipoLote.SelectedIndexChanged += delegate { FiltrarLotes(); };
            pagina.Controls.Add(cboTipoLote);

            Label lblCategoria = Tema.Etiqueta("Categoría");
            lblCategoria.Size = new Size(76, 24);
            lblCategoria.Location = new Point(312, 12);
            pagina.Controls.Add(lblCategoria);

            cboCategoriaLote = Tema.Combo(220);
            cboCategoriaLote.Items.Add("(Todas las categorías)");
            cboCategoriaLote.SelectedIndex = 0;
            cboCategoriaLote.Location = new Point(390, 10);
            cboCategoriaLote.SelectedIndexChanged += delegate { FiltrarLotes(); };
            pagina.Controls.Add(cboCategoriaLote);

            lblLotes = Tema.Nota("", 330);
            lblLotes.TextAlign = ContentAlignment.MiddleRight;
            lblLotes.Location = new Point(630, 12);
            pagina.Controls.Add(lblLotes);
        }

        // La columna "Id Lote" se muestra primero y con el título "N.º de lote".
        private static void MostrarNumeroDeLote(DataGridView grilla)
        {
            grilla.DataBindingComplete += delegate
            {
                if (grilla.Columns.Contains("Id Lote"))
                {
                    grilla.Columns["Id Lote"].HeaderText = "N.º de lote";
                    grilla.Columns["Id Lote"].DisplayIndex = 0;
                    grilla.Columns["Id Lote"].FillWeight = 60;
                }
                if (grilla.Columns.Contains("Id Baja"))
                {
                    grilla.Columns["Id Baja"].Visible = false;
                }
            };
        }

        private void CargarLotes()
        {
            DataTable lotes = BaseDatos.Consultar("sp_LotesSucursal", BaseDatos.Entero("@IdSucursal", Sesion.IdSucursal));
            lotes.Columns.Add("Categoría", typeof(string));
            lotes.Columns.Add("Tipo de lote", typeof(string));
            lotes.Columns["Categoría"].SetOrdinal(2);
            lotes.Columns["Tipo de lote"].SetOrdinal(3);

            // La categoría de cada artículo se toma de la lista de stock, que ya está cargada.
            DataTable stock = dgvStock.DataSource as DataTable;
            foreach (DataRow lote in lotes.Rows)
            {
                string categoria = "";
                if (stock != null)
                {
                    foreach (DataRow articulo in stock.Rows)
                    {
                        if (articulo["Artículo"].ToString() == lote["Artículo"].ToString())
                        {
                            categoria = articulo["Categoría"].ToString();
                            break;
                        }
                    }
                }
                lote["Categoría"] = categoria;

                // Tipo de lote según su vencimiento.
                string tipo;
                if (lote["Fecha de Vencimiento"] == DBNull.Value)
                {
                    tipo = "No perecedero";
                }
                else
                {
                    int dias = Convert.ToInt32(lote["Días para Vencer"]);
                    if (dias < 0)
                    {
                        tipo = "Vencido";
                    }
                    else if (dias <= 30)
                    {
                        tipo = "Por vencer";
                    }
                    else
                    {
                        tipo = "Vigente";
                    }
                }
                lote["Tipo de lote"] = tipo;
            }

            // El filtro de categorías se arma con las categorías que hay en el stock, sin perder la elegida.
            cargandoFiltros = true;
            string elegida = cboCategoriaLote.Text;
            cboCategoriaLote.Items.Clear();
            cboCategoriaLote.Items.Add("(Todas las categorías)");
            if (stock != null)
            {
                foreach (DataRow articulo in stock.Rows)
                {
                    string categoria = articulo["Categoría"].ToString();
                    if (!cboCategoriaLote.Items.Contains(categoria))
                    {
                        cboCategoriaLote.Items.Add(categoria);
                    }
                }
            }
            int posicion = cboCategoriaLote.Items.IndexOf(elegida);
            cboCategoriaLote.SelectedIndex = posicion < 0 ? 0 : posicion;
            cargandoFiltros = false;

            dgvLotes.DataSource = lotes;
            FiltrarLotes();
        }

        private void FiltrarLotes()
        {
            DataTable lotes = dgvLotes.DataSource as DataTable;
            if (lotes == null || cargandoFiltros)
            {
                return;
            }
            string filtro = "";
            if (cboTipoLote.SelectedIndex > 0)
            {
                filtro = "[Tipo de lote] = '" + cboTipoLote.Text + "'";
            }
            if (cboCategoriaLote.SelectedIndex > 0)
            {
                filtro += (filtro == "" ? "" : " AND ") + "[Categoría] = '" + cboCategoriaLote.Text.Replace("'", "''") + "'";
            }
            lotes.DefaultView.RowFilter = filtro;
            lblLotes.Text = lotes.DefaultView.Count + " lote(s) con existencia en la sucursal";
            ActualizarLoteSeleccionado();
        }

        // El tipo de lote se pinta de un color: verde vigente, ámbar por vencer, rojo vencido, azul no perecedero.
        private void ColorearLotes(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0 || dgvLotes.Columns[e.ColumnIndex].Name != "Tipo de lote" || e.Value == null)
            {
                return;
            }
            switch (e.Value.ToString())
            {
                case "Vencido":
                    e.CellStyle.BackColor = Tema.RojoClaro;
                    e.CellStyle.ForeColor = Tema.RojoOscuro;
                    break;
                case "Por vencer":
                    e.CellStyle.BackColor = Tema.AmbarClaro;
                    break;
                case "No perecedero":
                    e.CellStyle.BackColor = Tema.AzulClaro;
                    e.CellStyle.ForeColor = Tema.Azul;
                    break;
                default:
                    e.CellStyle.BackColor = Tema.VerdeClaro;
                    e.CellStyle.ForeColor = Tema.Verde;
                    break;
            }
        }

        private const string TextoSinSeleccion =
            "Seleccione un producto en Stock disponible, o un lote en Lotes, Por vencer o Vencidos.";

        private void CrearPanelBaja()
        {
            Panel tarjeta = Tema.Tarjeta("Dar de baja un producto (vencido, dañado, defectuoso o perdido)", 20, 476, 980, 176);
            Controls.Add(tarjeta);

            // Primera fila: qué producto y qué lote se va a dar de baja.
            lblLote = Tema.Nota(TextoSinSeleccion, 940);
            lblLote.Font = Tema.FuenteNegrita;
            lblLote.ForeColor = Tema.Rojo;
            lblLote.Location = new Point(14, 48);
            tarjeta.Controls.Add(lblLote);

            // Segunda fila: los lotes del producto elegido (un mismo producto puede tener varios lotes).
            Label lblLoteBaja = Tema.Etiqueta("Lote");
            lblLoteBaja.Location = new Point(14, 82);
            lblLoteBaja.Size = new Size(70, 24);
            tarjeta.Controls.Add(lblLoteBaja);
            cboLoteBaja = Tema.Combo(674);
            cboLoteBaja.Location = new Point(86, 80);
            cboLoteBaja.SelectedIndexChanged += delegate
            {
                if (!llenandoLotesBaja)
                {
                    MostrarLoteElegido();
                }
            };
            tarjeta.Controls.Add(cboLoteBaja);

            Label lblCantidad = Tema.Etiqueta("Cantidad");
            lblCantidad.Location = new Point(14, 122);
            lblCantidad.Size = new Size(70, 24);
            tarjeta.Controls.Add(lblCantidad);
            nudCantidadBaja = Tema.Numero(100, 2, 99999999);
            nudCantidadBaja.Location = new Point(86, 120);
            tarjeta.Controls.Add(nudCantidadBaja);

            Label lblMotivo = Tema.Etiqueta("Motivo");
            lblMotivo.Location = new Point(204, 122);
            lblMotivo.Size = new Size(60, 24);
            tarjeta.Controls.Add(lblMotivo);
            cboMotivo = Tema.Combo(180);
            cboMotivo.Items.AddRange(new object[] { "Vencido", "Dañado o defectuoso", "Perdido" });
            cboMotivo.SelectedIndex = 0;
            cboMotivo.Location = new Point(266, 120);
            tarjeta.Controls.Add(cboMotivo);

            Label lblObservacion = Tema.Etiqueta("Observación");
            lblObservacion.Location = new Point(460, 122);
            lblObservacion.Size = new Size(95, 24);
            tarjeta.Controls.Add(lblObservacion);
            txtObservacion = Tema.Caja(206);
            txtObservacion.MaxLength = 200;
            txtObservacion.PlaceholderText = "Qué pasó con el producto";
            txtObservacion.Location = new Point(556, 120);
            tarjeta.Controls.Add(txtObservacion);

            btnDarDeBaja = Tema.BotonPrincipal("Dar de baja", 180);
            btnDarDeBaja.Location = new Point(780, 116);
            btnDarDeBaja.Click += DarDeBaja;
            tarjeta.Controls.Add(btnDarDeBaja);

            if (Sesion.EsEmpleado)
            {
                btnDarDeBaja.Enabled = false;
                cboLoteBaja.Enabled = false;
                lblLote.Text = "Solo un supervisor o administrador puede dar de baja productos.";
            }
        }

        private void CargarTodo()
        {
            try
            {
                dgvStock.DataSource = BaseDatos.Consultar("sp_StockSucursal", BaseDatos.Entero("@IdSucursal", Sesion.IdSucursal));
                if (dgvStock.Columns.Contains("Id Artículo"))
                {
                    dgvStock.Columns["Id Artículo"].Visible = false;
                }
                CargarLotes();
                CargarPorVencer();
                dgvVencidos.DataSource = BaseDatos.Consultar("sp_ProductosVencidos", BaseDatos.Entero("@IdSucursal", Sesion.IdSucursal));
                // Esta lista de bajas incluye el número de lote de cada baja.
                dgvBajas.DataSource = BaseDatos.Consultar("sp_ListarBajas", BaseDatos.Entero("@IdSucursal", Sesion.IdSucursal));
            }
            catch (Exception ex)
            {
                Mensaje.Error(ex);
            }
        }

        public override void IrATarea(string tarea)
        {
            if (tarea == "Stock")
            {
                pestanas.SelectedIndex = 0;
            }
            else if (tarea == "PorVencer" || tarea == "PorVencer15")
            {
                if (tarea == "PorVencer15")
                {
                    nudDias.Value = 15;
                    CargarPorVencer();
                }
                pestanas.SelectedIndex = 2;
            }
            else if (tarea == "Vencidos")
            {
                pestanas.SelectedIndex = 3;
            }
            else if (tarea == "Lotes")
            {
                pestanas.SelectedIndex = 1;
            }
        }

        private void CargarPorVencer()
        {
            try
            {
                dgvPorVencer.DataSource = BaseDatos.Consultar("sp_ProductosPorVencer",
                    BaseDatos.Entero("@IdSucursal", Sesion.IdSucursal),
                    BaseDatos.Entero("@Dias", (int)nudDias.Value));
            }
            catch (Exception ex)
            {
                Mensaje.Error(ex);
            }
        }

        private void ColorearStock(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }
            DataGridViewRow fila = dgvStock.Rows[e.RowIndex];
            decimal disponible = Convert.ToDecimal(fila.Cells["Stock Disponible"].Value);
            decimal minimo = Convert.ToDecimal(fila.Cells["Stock Mínimo"].Value);
            decimal vencido = Convert.ToDecimal(fila.Cells["Stock Vencido"].Value);

            if (vencido > 0)
            {
                e.CellStyle.BackColor = Tema.AmbarClaro;
            }
            else if (disponible < minimo)
            {
                e.CellStyle.BackColor = Tema.RojoClaro;
            }
            else
            {
                e.CellStyle.BackColor = Tema.VerdeClaro;
            }
        }

        private void ColorearPorVencer(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }
            object dias = dgvPorVencer.Rows[e.RowIndex].Cells["Días para Vencer"].Value;
            if (dias != null && dias != DBNull.Value && Convert.ToInt32(dias) <= 7)
            {
                e.CellStyle.BackColor = Tema.RojoClaro;
            }
            else
            {
                e.CellStyle.BackColor = Tema.AmbarClaro;
            }
        }

        // Lista de la pestaña que se está viendo (null en "Bajas registradas").
        private DataGridView GrillaVisible()
        {
            switch (pestanas.SelectedIndex)
            {
                case 0: return dgvStock;
                case 1: return dgvLotes;
                case 2: return dgvPorVencer;
                case 3: return dgvVencidos;
                default: return null;
            }
        }

        // Toma el producto elegido en la pestaña visible y carga sus lotes en el panel de baja.
        // En Stock disponible se elige el producto; en las otras pestañas, además, queda marcado el lote de la fila.
        private void ActualizarLoteSeleccionado()
        {
            // Mientras se arma la pantalla todavía no existe el panel de baja.
            if (cboLoteBaja == null || lblLote == null || btnDarDeBaja == null || Sesion.EsEmpleado)
            {
                return;
            }

            DataGridView grilla = GrillaVisible();
            object articulo = grilla == null ? null : Tema.ValorFila(grilla, "Artículo");
            object lotePreferido = grilla == null || grilla == dgvStock ? null : Tema.ValorFila(grilla, "Id Lote");
            articuloParaBaja = articulo == null ? null : articulo.ToString();

            llenandoLotesBaja = true;
            cboLoteBaja.Items.Clear();
            int elegido = -1;
            DataTable lotes = dgvLotes.DataSource as DataTable;
            if (articuloParaBaja != null && lotes != null)
            {
                foreach (DataRow lote in lotes.Rows)
                {
                    if (lote["Artículo"].ToString() != articuloParaBaja)
                    {
                        continue;
                    }
                    string vence = lote["Fecha de Vencimiento"] == DBNull.Value
                        ? "sin vencimiento"
                        : "vence el " + Convert.ToDateTime(lote["Fecha de Vencimiento"]).ToString("dd/MM/yyyy");
                    string texto = "Lote N.º " + lote["Id Lote"] + "  ·  quedan "
                        + Convert.ToDecimal(lote["Cantidad Disponible"]).ToString("#,##0.##") + " " + lote["Unidad"]
                        + "  ·  " + vence + "  ·  " + lote["Tipo de lote"];
                    cboLoteBaja.Items.Add(new Opcion(lote["Id Lote"], texto));
                    if (lotePreferido != null && Convert.ToInt32(lote["Id Lote"]) == Convert.ToInt32(lotePreferido))
                    {
                        elegido = cboLoteBaja.Items.Count - 1;
                    }
                }
            }
            if (cboLoteBaja.Items.Count > 0)
            {
                cboLoteBaja.SelectedIndex = elegido < 0 ? 0 : elegido;
            }
            llenandoLotesBaja = false;

            MostrarLoteElegido();
        }

        // Fila (de la lista de lotes) del lote elegido en el panel de baja; null si no hay ninguno.
        private DataRow LoteElegido()
        {
            Opcion opcion = cboLoteBaja.SelectedItem as Opcion;
            DataTable lotes = dgvLotes.DataSource as DataTable;
            if (opcion == null || lotes == null)
            {
                return null;
            }
            foreach (DataRow lote in lotes.Rows)
            {
                if (Convert.ToInt32(lote["Id Lote"]) == Convert.ToInt32(opcion.Valor))
                {
                    return lote;
                }
            }
            return null;
        }

        // Escribe en rojo qué producto y qué lote se va a dar de baja, y propone cantidad y motivo.
        private void MostrarLoteElegido()
        {
            DataRow lote = LoteElegido();
            if (lote == null)
            {
                nudCantidadBaja.Value = 0;
                if (articuloParaBaja == null)
                {
                    lblLote.Text = TextoSinSeleccion;
                }
                else
                {
                    lblLote.Text = "Producto: " + articuloParaBaja + "  ·  no tiene existencias en su sucursal, no hay nada que dar de baja.";
                }
                return;
            }

            decimal disponible = Convert.ToDecimal(lote["Cantidad Disponible"]);
            lblLote.Text = "Producto: " + lote["Artículo"] + "  ·  lote N.º " + lote["Id Lote"] + "  ·  quedan "
                + disponible.ToString("#,##0.##") + " " + lote["Unidad"];
            if (cboLoteBaja.Items.Count > 1)
            {
                lblLote.Text += "  ·  este producto tiene " + cboLoteBaja.Items.Count + " lotes: elija cuál";
            }

            if (lote["Tipo de lote"].ToString() == "Vencido")
            {
                // Un lote vencido se da de baja completo.
                nudCantidadBaja.Value = Math.Min(disponible, nudCantidadBaja.Maximum);
                cboMotivo.SelectedIndex = 0;
            }
            else
            {
                // Un lote que todavía no venció solo puede salir por daño, defecto o pérdida.
                nudCantidadBaja.Value = 0;
                if (cboMotivo.SelectedIndex == 0)
                {
                    cboMotivo.SelectedIndex = 1;
                }
            }
        }

        // La base guarda tres motivos: Vencido, Dañado y Perdido. Un producto defectuoso se registra como Dañado
        // y el detalle (qué defecto tiene) va en la observación.
        private string MotivoParaLaBase()
        {
            return cboMotivo.SelectedIndex == 1 ? "Dañado" : cboMotivo.Text;
        }

        private void DarDeBaja(object sender, EventArgs e)
        {
            DataRow lote = LoteElegido();
            if (lote == null)
            {
                Mensaje.Aviso(TextoSinSeleccion);
                return;
            }
            object idLote = lote["Id Lote"];
            string articulo = lote["Artículo"].ToString();
            string unidad = lote["Unidad"].ToString();
            decimal disponible = Convert.ToDecimal(lote["Cantidad Disponible"]);
            bool vencido = lote["Tipo de lote"].ToString() == "Vencido";

            if (nudCantidadBaja.Value <= 0)
            {
                Mensaje.Aviso("Escriba la cantidad de " + articulo + " que quiere dar de baja (mayor a cero).");
                nudCantidadBaja.Focus();
                return;
            }
            if (nudCantidadBaja.Value > disponible)
            {
                Mensaje.Aviso("En el lote N.º " + idLote + " de " + articulo + " solo quedan " + disponible.ToString("#,##0.##") + " " + unidad + ".");
                return;
            }
            if (!vencido && cboMotivo.Text == "Vencido")
            {
                Mensaje.Aviso("Este lote todavía no venció. Elija el motivo \"Dañado o defectuoso\" o \"Perdido\".");
                return;
            }
            if (cboMotivo.Text != "Vencido" && txtObservacion.Text.Trim() == "")
            {
                Mensaje.Aviso("Escriba en Observación qué pasó con el producto (por ejemplo: \"bolsas rotas por humedad\" o \"frazadas con defecto de fábrica\").");
                txtObservacion.Focus();
                return;
            }
            if (!Mensaje.Confirmar("¿Dar de baja " + nudCantidadBaja.Value.ToString("#,##0.##") + " " + unidad + " de " + articulo
                + " (lote N.º " + idLote + ") por motivo " + cboMotivo.Text + "?\n\nEsta acción no se puede deshacer."))
            {
                return;
            }

            try
            {
                BaseDatos.Ejecutar("sp_DarDeBaja",
                    BaseDatos.Entero("@IdLote", idLote),
                    BaseDatos.Entero("@IdUsuario", Sesion.IdUsuario),
                    BaseDatos.Decimal("@Cantidad", nudCantidadBaja.Value),
                    BaseDatos.Texto("@Motivo", 20, MotivoParaLaBase()),
                    BaseDatos.Texto("@Observacion", 200, txtObservacion.Text));

                Mensaje.Exito("Baja registrada.");
                nudCantidadBaja.Value = 0;
                txtObservacion.Clear();
                CargarTodo();
            }
            catch (Exception ex)
            {
                Mensaje.Error(ex);
            }
        }
    }
}
