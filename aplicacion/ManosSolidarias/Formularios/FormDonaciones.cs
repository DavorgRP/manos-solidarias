using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace ManosSolidarias
{
    public class FormDonaciones : FormBase
    {
        private ComboBox cboDonante;
        private ComboBox cboCampana;
        private NumericUpDown nudMonto;
        private TextBox txtObservacion;

        private TextBox txtNombreDonante;
        private ComboBox cboTipoDonante;
        private TextBox txtTelefonoDonante;
        private TextBox txtCorreoDonante;

        private ComboBox cboArticulo;
        private NumericUpDown nudCantidad;
        private CheckBox chkVence;
        private DateTimePicker dtpVencimiento;
        private DataGridView dgvLista;
        private DataTable tablaLista;
        private DataTable tablaArticulos;

        public override bool TieneCambiosPendientes
        {
            get { return tablaLista != null && tablaLista.Rows.Count > 0; }
        }

        public FormDonaciones() : base("Recepción de donaciones")
        {
            CrearDatosDonacion();
            CrearNuevoDonante();
            CrearProductos();
            BotonCabecera("Artículos", 110, delegate
            {
                MostrarListado("Artículos", "Articulos", "sp_ListarArticulos", null, null, null, null, null);
            });
            BotonCabecera("Donantes", 110, delegate
            {
                MostrarListado("Donantes", "Donantes", "sp_ListarDonantesCompleto", null, null, null, null, null);
            });
            BotonCabecera("Donaciones registradas", 200, delegate
            {
                MostrarListado("Donaciones registradas", "Donaciones", "sp_ListarDonaciones",
                    "@IdSucursal", Sesion.SucursalVisible, "Id Donación", "sp_ListarLotesDonacion", "@IdDonacion", "Productos de la donación");
            });
            Load += delegate { CargarCombos(); };

            TerminarDiseno();
        }

        private void CrearDatosDonacion()
        {
            Panel tarjeta = Tema.Tarjeta("1. Datos de la donación", 20, 60, 420, 236);
            Controls.Add(tarjeta);
            int y = 52;

            cboDonante = Tema.Combo(260);
            Tema.Fila(tarjeta, "Donante", cboDonante, ref y);

            cboCampana = Tema.Combo(260);
            Tema.Fila(tarjeta, "Campaña", cboCampana, ref y);

            nudMonto = Tema.Numero(160, 2, 1000000);
            Tema.Fila(tarjeta, "Dinero (Bs)", nudMonto, ref y);

            txtObservacion = Tema.Caja(260);
            txtObservacion.MaxLength = 200;
            txtObservacion.PlaceholderText = "Opcional";
            Tema.Fila(tarjeta, "Observación", txtObservacion, ref y);

            Label nota = Tema.Nota("Si la donación es solo de productos, deje el dinero en 0.", 390);
            nota.Location = new Point(14, y + 2);
            tarjeta.Controls.Add(nota);
        }

        private void CrearNuevoDonante()
        {
            Panel tarjeta = Tema.Tarjeta("¿Donante nuevo?", 20, 308, 420, 254);
            Controls.Add(tarjeta);
            int y = 52;

            txtNombreDonante = Tema.Caja(260);
            txtNombreDonante.MaxLength = 120;
            txtNombreDonante.PlaceholderText = "Persona, empresa o parroquia";
            txtNombreDonante.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            txtNombreDonante.AutoCompleteSource = AutoCompleteSource.CustomSource;
            txtNombreDonante.Leave += RevisarDonanteExistente;
            Tema.Fila(tarjeta, "Nombre", txtNombreDonante, ref y);

            cboTipoDonante = Tema.Combo(260);
            cboTipoDonante.Items.AddRange(new object[] { "Persona", "Empresa", "Parroquia", "Fundación", "Cooperación internacional", "Entidad pública" });
            cboTipoDonante.SelectedIndex = 0;
            Tema.Fila(tarjeta, "Tipo", cboTipoDonante, ref y);

            txtTelefonoDonante = Tema.Caja(120);
            txtTelefonoDonante.MaxLength = 8;
            txtTelefonoDonante.PlaceholderText = "8 dígitos";
            Tema.SoloDigitos(txtTelefonoDonante);
            Tema.Fila(tarjeta, "Teléfono", txtTelefonoDonante, ref y);

            txtCorreoDonante = Tema.Caja(260);
            txtCorreoDonante.MaxLength = 100;
            txtCorreoDonante.PlaceholderText = "Opcional";
            Tema.Fila(tarjeta, "Correo", txtCorreoDonante, ref y);

            Button btnGuardar = Tema.BotonSecundario("Guardar donante", 260);
            btnGuardar.Location = new Point(142, y);
            btnGuardar.Click += GuardarDonante;
            tarjeta.Controls.Add(btnGuardar);
        }

        private void CrearProductos()
        {
            Panel tarjeta = Tema.Tarjeta("2. Productos recibidos", 460, 60, 540, 590);
            Controls.Add(tarjeta);
            int y = 52;

            cboArticulo = Tema.Combo(270);
            cboArticulo.SelectedIndexChanged += CambioArticulo;
            Button btnArticuloNuevo = Tema.BotonSecundario("+ Nuevo", 100);
            btnArticuloNuevo.Height = 30;
            btnArticuloNuevo.Font = Tema.FuentePequena;
            btnArticuloNuevo.Location = new Point(422, y);
            btnArticuloNuevo.Click += ArticuloNuevo;
            tarjeta.Controls.Add(btnArticuloNuevo);
            Tema.Fila(tarjeta, "Artículo", cboArticulo, ref y);

            Label notaArticulo = Tema.Nota("¿El producto no está en la lista? Presione + Nuevo para registrarlo.", 384);
            notaArticulo.Location = new Point(142, y - 6);
            tarjeta.Controls.Add(notaArticulo);
            y += 18;

            nudCantidad = Tema.Numero(140, 2, 100000);
            Tema.Fila(tarjeta, "Cantidad", nudCantidad, ref y);

            chkVence = Tema.Casilla("Tiene fecha de vencimiento");
            chkVence.Checked = true;
            chkVence.Location = new Point(142, y);
            chkVence.CheckedChanged += delegate { dtpVencimiento.Enabled = chkVence.Checked; };
            tarjeta.Controls.Add(chkVence);
            y += 32;

            dtpVencimiento = Tema.Fecha(160);
            dtpVencimiento.MinDate = DateTime.Today.AddDays(1);
            dtpVencimiento.Value = DateTime.Today.AddMonths(6);
            Tema.Fila(tarjeta, "Vence el", dtpVencimiento, ref y);

            Button btnAgregar = Tema.BotonSecundario("Agregar a la lista", 200);
            btnAgregar.Location = new Point(142, y);
            btnAgregar.Click += AgregarALista;
            tarjeta.Controls.Add(btnAgregar);

            Button btnQuitar = Tema.BotonSecundario("Quitar", 100);
            btnQuitar.Location = new Point(352, y);
            btnQuitar.Click += QuitarDeLista;
            tarjeta.Controls.Add(btnQuitar);
            y += 50;

            tablaLista = new DataTable();
            tablaLista.Columns.Add("Id Artículo", typeof(int));
            tablaLista.Columns.Add("Artículo", typeof(string));
            tablaLista.Columns.Add("Cantidad", typeof(decimal));
            tablaLista.Columns.Add("Unidad", typeof(string));
            tablaLista.Columns.Add("Vence el", typeof(DateTime));

            dgvLista = Tema.Grilla();
            dgvLista.Location = new Point(14, y);
            dgvLista.Size = new Size(512, 280);
            Tema.OcultarColumna(dgvLista, "Id Artículo");
            dgvLista.DataSource = tablaLista;
            tarjeta.Controls.Add(dgvLista);
            y += 292;

            Button btnRegistrar = Tema.BotonPrincipal("Registrar donación", 512);
            btnRegistrar.Location = new Point(14, y);
            btnRegistrar.Click += RegistrarDonacion;
            tarjeta.Controls.Add(btnRegistrar);
        }

        private void CargarCombos()
        {
            try
            {
                LlenarDonantes();
                Tema.LlenarCombo(cboCampana, BaseDatos.Consultar("sp_ListarCampanas", BaseDatos.Entero("@IdSucursal", Sesion.IdSucursal)),
                    "Id Campaña", "Campaña", "(Sin campaña)");
                LlenarArticulos();
                if (dgvLista.Columns.Contains("Id Artículo"))
                {
                    dgvLista.Columns["Id Artículo"].Visible = false;
                }
            }
            catch (Exception ex)
            {
                Mensaje.Error(ex);
            }
        }

        private void LlenarArticulos()
        {
            tablaArticulos = BaseDatos.Consultar("sp_ListarArticulos");
            Tema.LlenarCombo(cboArticulo, tablaArticulos, "Id Artículo", "Artículo", null);
        }

        private void ArticuloNuevo(object sender, EventArgs e)
        {
            using (FormArticuloNuevo dialogo = new FormArticuloNuevo(""))
            {
                if (dialogo.ShowDialog(this) != DialogResult.OK)
                {
                    return;
                }
                try
                {
                    LlenarArticulos();
                    cboArticulo.SelectedValue = dialogo.IdArticulo;
                    nudCantidad.Focus();
                }
                catch (Exception ex)
                {
                    Mensaje.Error(ex);
                }
            }
        }

        private DataRow ArticuloSeleccionado()
        {
            if (cboArticulo.SelectedIndex < 0 || tablaArticulos == null)
            {
                return null;
            }
            return ((DataRowView)cboArticulo.SelectedItem).Row;
        }

        private void CambioArticulo(object sender, EventArgs e)
        {
            DataRow articulo = ArticuloSeleccionado();
            if (articulo == null)
            {
                return;
            }
            bool perecedero = Convert.ToBoolean(articulo["Es Perecedero"]);
            chkVence.Checked = perecedero;
            chkVence.Enabled = !perecedero;
        }

        private void LlenarDonantes()
        {
            DataTable donantes = BaseDatos.Consultar("sp_ListarDonantes");
            AutoCompleteStringCollection nombres = new AutoCompleteStringCollection();
            foreach (DataRow fila in donantes.Rows)
            {
                nombres.Add(fila["Donante"].ToString());
            }
            txtNombreDonante.AutoCompleteCustomSource = nombres;
            Tema.LlenarCombo(cboDonante, donantes, "Id Donante", "Donante", "(Donante anónimo)");
        }

        private void RevisarDonanteExistente(object sender, EventArgs e)
        {
            string nombre = txtNombreDonante.Text.Trim();
            DataTable donantes = cboDonante.DataSource as DataTable;
            if (nombre == "" || donantes == null)
            {
                return;
            }
            foreach (DataRow fila in donantes.Rows)
            {
                if (fila["Id Donante"] != DBNull.Value
                    && string.Equals(fila["Donante"].ToString().Trim(), nombre, StringComparison.CurrentCultureIgnoreCase))
                {
                    cboDonante.SelectedValue = Convert.ToInt32(fila["Id Donante"]);
                    txtNombreDonante.Clear();
                    txtTelefonoDonante.Clear();
                    txtCorreoDonante.Clear();
                    Mensaje.Exito("\"" + fila["Donante"] + "\" ya está registrado como donante.\n\nQuedó seleccionado; no hace falta volver a escribir sus datos.");
                    return;
                }
            }
        }

        private void GuardarDonante(object sender, EventArgs e)
        {
            if (txtNombreDonante.Text.Trim() == "")
            {
                Mensaje.Aviso("Escriba el nombre del donante.");
                return;
            }
            if (!Tema.TelefonoValido(txtTelefonoDonante.Text))
            {
                Mensaje.Aviso("El teléfono debe tener 8 dígitos (solo números), o quedar vacío.");
                txtTelefonoDonante.Focus();
                return;
            }
            if (!Tema.CorreoValido(txtCorreoDonante.Text))
            {
                Mensaje.Aviso("El correo no parece válido. Ejemplo: nombre@correo.com (o déjelo vacío).");
                txtCorreoDonante.Focus();
                return;
            }
            try
            {
                object id = BaseDatos.Escalar("sp_RegistrarDonante",
                    BaseDatos.Texto("@NombreDonante", 120, txtNombreDonante.Text),
                    BaseDatos.Texto("@TipoDonante", 30, cboTipoDonante.Text),
                    BaseDatos.Texto("@Telefono", 8, txtTelefonoDonante.Text),
                    BaseDatos.Texto("@Correo", 100, txtCorreoDonante.Text),
                    BaseDatos.Entero("@IdUsuario", Sesion.IdUsuario));

                LlenarDonantes();
                cboDonante.SelectedValue = Convert.ToInt32(id);
                txtNombreDonante.Clear();
                txtTelefonoDonante.Clear();
                txtCorreoDonante.Clear();
                Mensaje.Exito("Donante guardado y seleccionado.");
            }
            catch (Exception ex)
            {
                Mensaje.Error(ex);
            }
        }

        private void AgregarALista(object sender, EventArgs e)
        {
            DataRow articulo = ArticuloSeleccionado();
            if (articulo == null || nudCantidad.Value <= 0)
            {
                Mensaje.Aviso("Elija un artículo y una cantidad mayor a cero.");
                return;
            }

            object vence = chkVence.Checked ? (object)dtpVencimiento.Value.Date : DBNull.Value;
            foreach (DataRow existente in tablaLista.Rows)
            {
                if (Convert.ToInt32(existente["Id Artículo"]) == Convert.ToInt32(articulo["Id Artículo"]) && existente["Vence el"].Equals(vence))
                {
                    existente["Cantidad"] = Convert.ToDecimal(existente["Cantidad"]) + nudCantidad.Value;
                    nudCantidad.Value = 0;
                    return;
                }
            }

            DataRow fila = tablaLista.NewRow();
            fila["Id Artículo"] = articulo["Id Artículo"];
            fila["Artículo"] = articulo["Artículo"];
            fila["Cantidad"] = nudCantidad.Value;
            fila["Unidad"] = articulo["Unidad"];
            fila["Vence el"] = vence;
            tablaLista.Rows.Add(fila);
            nudCantidad.Value = 0;
        }

        private void QuitarDeLista(object sender, EventArgs e)
        {
            if (dgvLista.CurrentRow != null)
            {
                DataRowView vista = dgvLista.CurrentRow.DataBoundItem as DataRowView;
                if (vista != null)
                {
                    tablaLista.Rows.Remove(vista.Row);
                }
            }
        }

        private void RegistrarDonacion(object sender, EventArgs e)
        {
            if (tablaLista.Rows.Count == 0 && nudMonto.Value == 0)
            {
                Mensaje.Aviso("La donación debe tener productos en la lista o un monto en dinero.");
                return;
            }

            string resumen = tablaLista.Rows.Count + " producto(s)";
            if (nudMonto.Value > 0)
            {
                resumen += " y Bs " + nudMonto.Value.ToString("#,##0.00");
            }
            if (!Mensaje.Confirmar("¿Registrar la donación de " + resumen + " de " + cboDonante.Text + "?"))
            {
                return;
            }

            try
            {
                object idDonante = Tema.ValorCombo(cboDonante);
                object idCampana = Tema.ValorCombo(cboCampana);
                decimal monto = nudMonto.Value;
                string observacion = txtObservacion.Text;
                int idDonacion = 0;

                BaseDatos.EnTransaccion(delegate (SqlConnection conexion, SqlTransaction transaccion)
                {
                    object id = BaseDatos.Escalar(conexion, transaccion, "sp_RegistrarDonacion",
                        BaseDatos.Entero("@IdDonante", idDonante),
                        BaseDatos.Entero("@IdCampana", idCampana),
                        BaseDatos.Entero("@IdUsuario", Sesion.IdUsuario),
                        BaseDatos.Decimal("@MontoDinero", monto),
                        BaseDatos.Texto("@Observacion", 200, observacion));
                    idDonacion = Convert.ToInt32(id);

                    foreach (DataRow fila in tablaLista.Rows)
                    {
                        BaseDatos.Escalar(conexion, transaccion, "sp_AgregarLote",
                            BaseDatos.Entero("@IdDonacion", idDonacion),
                            BaseDatos.Entero("@IdArticulo", fila["Id Artículo"]),
                            BaseDatos.Decimal("@Cantidad", Convert.ToDecimal(fila["Cantidad"])),
                            BaseDatos.Fecha("@FechaVencimiento", fila["Vence el"]));
                    }
                });

                Mensaje.Exito("Donación N.º " + idDonacion + " registrada con " + tablaLista.Rows.Count + " producto(s). ¡Gracias por la solidaridad!");
                tablaLista.Rows.Clear();
                nudMonto.Value = 0;
                txtObservacion.Clear();
            }
            catch (Exception ex)
            {
                Mensaje.Error(ex);
            }
        }
    }
}
