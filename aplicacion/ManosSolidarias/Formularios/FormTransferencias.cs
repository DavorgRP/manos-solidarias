using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace ManosSolidarias
{
    public class FormTransferencias : FormBase
    {
        private DataGridView dgvTransferencias;
        private DataGridView dgvDetalle;
        private Button btnEnviar;
        private Button btnRechazar;
        private Button btnRecibir;
        private Label lblAyuda;

        private ComboBox cboArticulo;
        private DataGridView dgvExcedentes;
        private DataGridView dgvLotesOrigen;
        private NumericUpDown nudCantidad;
        private DataGridView dgvSolicitud;
        private DataTable tablaSolicitud;
        private TextBox txtMotivo;
        private Label lblOrigen;
        private int idSucursalOrigen;

        public override bool TieneCambiosPendientes
        {
            get { return tablaSolicitud != null && tablaSolicitud.Rows.Count > 0; }
        }

        public FormTransferencias() : base("Transferencias entre sucursales")
        {
            TabControl pestanas = new PestanasPlanas();
            pestanas.Location = new Point(20, 60);
            pestanas.Size = new Size(980, 590);
            pestanas.Font = Tema.Fuente;
            Controls.Add(pestanas);

            TabPage bandeja = new TabPage("Bandeja de transferencias");
            bandeja.BackColor = Color.White;
            pestanas.TabPages.Add(bandeja);
            CrearBandeja(bandeja);

            TabPage solicitar = new TabPage("Pedir recursos a otra sucursal");
            solicitar.BackColor = Color.White;
            pestanas.TabPages.Add(solicitar);
            CrearSolicitud(solicitar);

            Load += delegate { CargarBandeja(); CargarArticulos(); };

            TerminarDiseno();
        }

        private void CrearBandeja(TabPage pagina)
        {
            dgvTransferencias = Tema.Grilla();
            dgvTransferencias.Location = new Point(10, 10);
            dgvTransferencias.Size = new Size(950, 220);
            dgvTransferencias.SelectionChanged += SeleccionarTransferencia;
            pagina.Controls.Add(dgvTransferencias);

            btnEnviar = Tema.BotonPrincipal("Enviar recursos", 170);
            btnEnviar.Location = new Point(10, 242);
            btnEnviar.Click += delegate { Responder("sp_EnviarTransferencia", "@IdUsuarioResponde", "¿Enviar estos recursos? Se descontarán del stock de su sucursal.", "enviada: los recursos ya salieron de su stock"); };
            pagina.Controls.Add(btnEnviar);

            btnRechazar = Tema.BotonSecundario("Rechazar", 120);
            btnRechazar.Location = new Point(190, 242);
            btnRechazar.Click += delegate { Responder("sp_RechazarTransferencia", "@IdUsuarioResponde", "¿Rechazar esta solicitud? La otra sucursal no recibirá estos recursos.", "rechazada"); };
            pagina.Controls.Add(btnRechazar);

            btnRecibir = Tema.BotonPrincipal("Confirmar recepción", 190);
            btnRecibir.Location = new Point(320, 242);
            btnRecibir.Click += delegate { Responder("sp_RecibirTransferencia", "@IdUsuarioRecibe", "¿Confirma que los recursos llegaron a su sucursal?", "recibida: los recursos ya están en su stock"); };
            pagina.Controls.Add(btnRecibir);

            Button btnActualizar = Tema.BotonSecundario("Actualizar", 120);
            btnActualizar.Location = new Point(840, 242);
            btnActualizar.Click += delegate { CargarBandeja(); };
            pagina.Controls.Add(btnActualizar);

            lblAyuda = Tema.Nota("", 950);
            lblAyuda.Location = new Point(10, 290);
            pagina.Controls.Add(lblAyuda);

            dgvDetalle = Tema.Grilla();
            dgvDetalle.Location = new Point(10, 318);
            dgvDetalle.Size = new Size(950, 225);
            pagina.Controls.Add(dgvDetalle);

            btnEnviar.Enabled = false;
            btnRechazar.Enabled = false;
            btnRecibir.Enabled = false;
        }

        private void CrearSolicitud(TabPage pagina)
        {
            Label lblArticulo = Tema.Etiqueta("1. ¿Qué artículo necesita?");
            lblArticulo.Size = new Size(300, 24);
            lblArticulo.Font = Tema.FuenteNegrita;
            lblArticulo.Location = new Point(10, 10);
            pagina.Controls.Add(lblArticulo);

            cboArticulo = Tema.Combo(300);
            cboArticulo.Location = new Point(10, 38);
            pagina.Controls.Add(cboArticulo);

            Button btnExcedentes = Tema.BotonPrincipal("Buscar quién tiene", 200);
            btnExcedentes.Location = new Point(320, 34);
            btnExcedentes.Click += BuscarExcedentes;
            pagina.Controls.Add(btnExcedentes);

            Label lblSucursales = Tema.Nota("2. Sucursales con excedente (haga clic en una para ver sus lotes)", 520);
            lblSucursales.Location = new Point(10, 80);
            pagina.Controls.Add(lblSucursales);

            dgvExcedentes = Tema.Grilla();
            dgvExcedentes.Location = new Point(10, 104);
            dgvExcedentes.Size = new Size(520, 140);
            dgvExcedentes.SelectionChanged += delegate { CargarLotesOrigen(); };
            pagina.Controls.Add(dgvExcedentes);

            Label lblLotes = Tema.Nota("3. Lotes disponibles en esa sucursal", 520);
            lblLotes.Location = new Point(10, 254);
            pagina.Controls.Add(lblLotes);

            dgvLotesOrigen = Tema.Grilla();
            dgvLotesOrigen.Location = new Point(10, 278);
            dgvLotesOrigen.Size = new Size(520, 160);
            pagina.Controls.Add(dgvLotesOrigen);

            Label lblCantidad = Tema.Etiqueta("Cantidad");
            lblCantidad.Location = new Point(10, 456);
            lblCantidad.Size = new Size(70, 24);
            pagina.Controls.Add(lblCantidad);

            nudCantidad = Tema.Numero(120, 2, 100000);
            nudCantidad.Location = new Point(82, 454);
            pagina.Controls.Add(nudCantidad);

            Button btnAgregar = Tema.BotonSecundario("Agregar a la solicitud", 220);
            btnAgregar.Location = new Point(212, 450);
            btnAgregar.Click += AgregarASolicitud;
            pagina.Controls.Add(btnAgregar);

            Label lblSolicitud = Tema.Etiqueta("4. Su solicitud");
            lblSolicitud.Font = Tema.FuenteNegrita;
            lblSolicitud.Location = new Point(555, 10);
            pagina.Controls.Add(lblSolicitud);

            lblOrigen = Tema.Nota("Origen: (sin elegir)", 400);
            lblOrigen.ForeColor = Tema.Rojo;
            lblOrigen.Location = new Point(555, 38);
            pagina.Controls.Add(lblOrigen);

            tablaSolicitud = new DataTable();
            tablaSolicitud.Columns.Add("Id Lote", typeof(int));
            tablaSolicitud.Columns.Add("Artículo", typeof(string));
            tablaSolicitud.Columns.Add("Cantidad", typeof(decimal));
            tablaSolicitud.Columns.Add("Unidad", typeof(string));

            dgvSolicitud = Tema.Grilla();
            dgvSolicitud.Location = new Point(555, 64);
            dgvSolicitud.Size = new Size(405, 220);
            dgvSolicitud.DataSource = tablaSolicitud;
            pagina.Controls.Add(dgvSolicitud);

            Button btnQuitar = Tema.BotonSecundario("Quitar", 100);
            btnQuitar.Location = new Point(555, 292);
            btnQuitar.Click += delegate { QuitarDeSolicitud(); };
            pagina.Controls.Add(btnQuitar);

            Label lblMotivo = Tema.Etiqueta("Motivo de la solicitud");
            lblMotivo.Size = new Size(200, 24);
            lblMotivo.Location = new Point(555, 342);
            pagina.Controls.Add(lblMotivo);

            txtMotivo = Tema.Caja(405);
            txtMotivo.Multiline = true;
            txtMotivo.Height = 70;
            txtMotivo.MaxLength = 200;
            txtMotivo.Location = new Point(555, 368);
            pagina.Controls.Add(txtMotivo);

            Button btnEnviarSolicitud = Tema.BotonPrincipal("Enviar solicitud", 405);
            btnEnviarSolicitud.Location = new Point(555, 450);
            btnEnviarSolicitud.Click += EnviarSolicitud;
            pagina.Controls.Add(btnEnviarSolicitud);
        }

        // Deja marcada la primera transferencia que espera una acción de esta sucursal:
        // "PorResponder" = solicitudes que otra sucursal nos hizo; "PorRecibir" = envíos que debemos confirmar.
        public override void IrATarea(string tarea)
        {
            string estado;
            string columnaSucursal;
            if (tarea == "PorResponder")
            {
                estado = "Solicitada";
                columnaSucursal = "Sucursal de Origen";
            }
            else if (tarea == "PorRecibir")
            {
                estado = "Enviada";
                columnaSucursal = "Sucursal de Destino";
            }
            else
            {
                return;
            }
            if (!dgvTransferencias.Columns.Contains("Estado") || !dgvTransferencias.Columns.Contains(columnaSucursal))
            {
                return;
            }

            foreach (DataGridViewRow fila in dgvTransferencias.Rows)
            {
                if (Convert.ToString(fila.Cells["Estado"].Value) == estado
                    && Convert.ToString(fila.Cells[columnaSucursal].Value) == Sesion.Sucursal)
                {
                    dgvTransferencias.ClearSelection();
                    dgvTransferencias.CurrentCell = fila.Cells["Estado"];
                    fila.Selected = true;
                    return;
                }
            }
        }

        private void CargarBandeja()
        {
            try
            {
                dgvTransferencias.DataSource = BaseDatos.Consultar("sp_TransferenciasSucursal", BaseDatos.Entero("@IdSucursal", Sesion.IdSucursal));
            }
            catch (Exception ex)
            {
                Mensaje.Error(ex);
            }
        }

        private void CargarArticulos()
        {
            try
            {
                Tema.LlenarCombo(cboArticulo, BaseDatos.Consultar("sp_ListarArticulos"), "Id Artículo", "Artículo", null);
            }
            catch (Exception ex)
            {
                Mensaje.Error(ex);
            }
        }

        private void SeleccionarTransferencia(object sender, EventArgs e)
        {
            object id = Tema.ValorFila(dgvTransferencias, "Id Transferencia");
            btnEnviar.Enabled = false;
            btnRechazar.Enabled = false;
            btnRecibir.Enabled = false;
            if (id == null)
            {
                dgvDetalle.DataSource = null;
                lblAyuda.Text = "Su sucursal todavía no tiene transferencias. Para pedir recursos use la pestaña \"Pedir recursos a otra sucursal\".";
                return;
            }

            string estado = Tema.ValorFila(dgvTransferencias, "Estado").ToString();
            bool soyOrigen = Tema.ValorFila(dgvTransferencias, "Sucursal de Origen").ToString() == Sesion.Sucursal;
            bool soyDestino = Tema.ValorFila(dgvTransferencias, "Sucursal de Destino").ToString() == Sesion.Sucursal;

            if (estado == "Solicitada" && soyOrigen && Sesion.EsEmpleado)
            {
                lblAyuda.Text = "Otra sucursal le pide estos recursos. Avise a su supervisor: solo él puede enviarlos o rechazar la solicitud.";
            }
            else if (estado == "Solicitada" && soyOrigen)
            {
                btnEnviar.Enabled = true;
                btnRechazar.Enabled = true;
                lblAyuda.Text = "Otra sucursal le pide estos recursos. Revise el detalle y decida si los envía.";
            }
            else if (estado == "Enviada" && soyDestino)
            {
                btnRecibir.Enabled = true;
                lblAyuda.Text = "Estos recursos ya fueron enviados a su sucursal. Confirme cuando lleguen.";
            }
            else
            {
                lblAyuda.Text = "Transferencia N.º " + id + " en estado " + estado + ".";
            }

            try
            {
                dgvDetalle.DataSource = BaseDatos.Consultar("sp_DetalleTransferencia", BaseDatos.Entero("@IdTransferencia", id));
            }
            catch (Exception ex)
            {
                Mensaje.Error(ex);
            }
        }

        private void Responder(string procedimiento, string parametroUsuario, string pregunta, string resultado)
        {
            object id = Tema.ValorFila(dgvTransferencias, "Id Transferencia");
            if (id == null || !Mensaje.Confirmar(pregunta))
            {
                return;
            }
            try
            {
                BaseDatos.Ejecutar(procedimiento,
                    BaseDatos.Entero("@IdTransferencia", id),
                    BaseDatos.Entero(parametroUsuario, Sesion.IdUsuario));
                Mensaje.Exito("Transferencia N.º " + id + " " + resultado + ".");
                CargarBandeja();
            }
            catch (Exception ex)
            {
                Mensaje.Error(ex);
            }
        }

        private void BuscarExcedentes(object sender, EventArgs e)
        {
            if (cboArticulo.SelectedValue == null)
            {
                return;
            }
            try
            {
                DataTable tabla = BaseDatos.Consultar("sp_ExcedentesDisponibles", BaseDatos.Entero("@IdArticulo", cboArticulo.SelectedValue));
                DataView vista = tabla.DefaultView;
                vista.RowFilter = "[Id Sucursal] <> " + Sesion.IdSucursal;
                dgvExcedentes.DataSource = vista;
                if (vista.Count == 0)
                {
                    dgvLotesOrigen.DataSource = null;
                    Mensaje.Aviso("Por ahora ninguna otra sucursal tiene excedente de este artículo.");
                }
            }
            catch (Exception ex)
            {
                Mensaje.Error(ex);
            }
        }

        private void CargarLotesOrigen()
        {
            object idSucursal = Tema.ValorFila(dgvExcedentes, "Id Sucursal");
            if (idSucursal == null || cboArticulo.SelectedValue == null)
            {
                return;
            }
            try
            {
                dgvLotesOrigen.DataSource = BaseDatos.Consultar("sp_LotesDisponibles",
                    BaseDatos.Entero("@IdSucursal", idSucursal),
                    BaseDatos.Entero("@IdArticulo", cboArticulo.SelectedValue));
            }
            catch (Exception ex)
            {
                Mensaje.Error(ex);
            }
        }

        private void AgregarASolicitud(object sender, EventArgs e)
        {
            object idSucursal = Tema.ValorFila(dgvExcedentes, "Id Sucursal");
            object idLote = Tema.ValorFila(dgvLotesOrigen, "Id Lote");
            if (idSucursal == null || idLote == null || nudCantidad.Value <= 0)
            {
                Mensaje.Aviso("Elija una sucursal, un lote y una cantidad mayor a cero.");
                return;
            }
            if (tablaSolicitud.Rows.Count > 0 && Convert.ToInt32(idSucursal) != idSucursalOrigen)
            {
                Mensaje.Aviso("Una solicitud solo puede pedirse a una sucursal. Envíe esta solicitud primero o quite los lotes de la lista.");
                return;
            }
            // Si el lote ya está en la solicitud se suma a esa fila (la base no acepta el mismo lote dos veces).
            DataRow existente = null;
            foreach (DataRow anotada in tablaSolicitud.Rows)
            {
                if (Convert.ToInt32(anotada["Id Lote"]) == Convert.ToInt32(idLote))
                {
                    existente = anotada;
                }
            }
            decimal yaPedido = existente == null ? 0 : Convert.ToDecimal(existente["Cantidad"]);
            decimal disponible = Convert.ToDecimal(Tema.ValorFila(dgvLotesOrigen, "Cantidad Disponible"));
            if (yaPedido + nudCantidad.Value > disponible)
            {
                Mensaje.Aviso("Esa sucursal solo tiene " + disponible.ToString("#,##0.##") + " en este lote" +
                              (yaPedido > 0 ? " y usted ya anotó " + yaPedido.ToString("#,##0.##") + "." : "."));
                return;
            }
            if (existente != null)
            {
                existente["Cantidad"] = yaPedido + nudCantidad.Value;
                nudCantidad.Value = 0;
                return;
            }

            idSucursalOrigen = Convert.ToInt32(idSucursal);
            lblOrigen.Text = "Origen: " + Tema.ValorFila(dgvExcedentes, "Sucursal");

            DataRow fila = tablaSolicitud.NewRow();
            fila["Id Lote"] = idLote;
            fila["Artículo"] = Tema.ValorFila(dgvLotesOrigen, "Artículo");
            fila["Cantidad"] = nudCantidad.Value;
            fila["Unidad"] = Tema.ValorFila(dgvLotesOrigen, "Unidad");
            tablaSolicitud.Rows.Add(fila);
            nudCantidad.Value = 0;
        }

        private void QuitarDeSolicitud()
        {
            if (dgvSolicitud.CurrentRow == null)
            {
                return;
            }
            // Se busca la fila real de la tabla: si la grilla está ordenada, su posición no coincide.
            DataRowView vista = dgvSolicitud.CurrentRow.DataBoundItem as DataRowView;
            if (vista == null)
            {
                return;
            }
            tablaSolicitud.Rows.Remove(vista.Row);
            if (tablaSolicitud.Rows.Count == 0)
            {
                // Lista vacía: ya se puede pedir a otra sucursal.
                idSucursalOrigen = 0;
                lblOrigen.Text = "Origen: (sin elegir)";
            }
        }

        private void EnviarSolicitud(object sender, EventArgs e)
        {
            if (tablaSolicitud.Rows.Count == 0)
            {
                Mensaje.Aviso("Agregue al menos un lote a la solicitud.");
                return;
            }
            if (txtMotivo.Text.Trim() == "")
            {
                Mensaje.Aviso("Escriba el motivo, por ejemplo: \"Familias afectadas por la helada\".");
                return;
            }

            try
            {
                string motivo = txtMotivo.Text;
                int idTransferencia = 0;

                BaseDatos.EnTransaccion(delegate (SqlConnection conexion, SqlTransaction transaccion)
                {
                    object id = BaseDatos.Escalar(conexion, transaccion, "sp_SolicitarTransferencia",
                        BaseDatos.Entero("@IdSucursalOrigen", idSucursalOrigen),
                        BaseDatos.Entero("@IdUsuarioSolicita", Sesion.IdUsuario),
                        BaseDatos.Texto("@Motivo", 200, motivo));
                    idTransferencia = Convert.ToInt32(id);

                    foreach (DataRow fila in tablaSolicitud.Rows)
                    {
                        BaseDatos.Ejecutar(conexion, transaccion, "sp_AgregarLoteTransferencia",
                            BaseDatos.Entero("@IdTransferencia", idTransferencia),
                            BaseDatos.Entero("@IdLote", fila["Id Lote"]),
                            BaseDatos.Decimal("@Cantidad", Convert.ToDecimal(fila["Cantidad"])));
                    }
                });

                Mensaje.Exito("Solicitud N.º " + idTransferencia + " enviada. La otra sucursal la verá en su bandeja.");
                tablaSolicitud.Rows.Clear();
                txtMotivo.Clear();
                lblOrigen.Text = "Origen: (sin elegir)";
                idSucursalOrigen = 0;
                CargarBandeja();
            }
            catch (Exception ex)
            {
                Mensaje.Error(ex);
            }
        }
    }
}
