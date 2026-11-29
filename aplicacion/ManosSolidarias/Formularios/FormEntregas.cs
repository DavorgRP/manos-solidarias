using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using System.Globalization;

namespace ManosSolidarias
{
    public class FormEntregas : FormBase
    {
        private RadioButton rbFamilia;
        private RadioButton rbInstitucion;
        private TextBox txtBuscar;
        private Button btnBuscar;
        private DataGridView dgvFamilias;
        private ComboBox cboInstitucion;
        private ComboBox cboEmergencia;
        private TextBox txtObservacion;
        private Label lblBeneficiario;

        private ComboBox cboArticulo;
        private DataGridView dgvLotes;
        private NumericUpDown nudCantidad;
        private DataGridView dgvLista;
        private DataTable tablaLista;
        private Label lblDisponible;

        private int idFamiliaConsultada;
        private string textoUltimaAyuda = "";
        private bool familiaBloqueada;

        public override bool TieneCambiosPendientes
        {
            get { return tablaLista != null && tablaLista.Rows.Count > 0; }
        }

        public FormEntregas() : base("Entrega de ayuda")
        {
            CrearBeneficiario();
            CrearProductos();
            Load += delegate { CargarCombos(); };

            TerminarDiseno();
        }

        private void CrearBeneficiario()
        {
            Panel tarjeta = Tema.Tarjeta("1. ¿Quién recibe la ayuda?", 20, 60, 420, 590);
            Controls.Add(tarjeta);

            rbFamilia = new RadioButton();
            rbFamilia.Text = "Una familia";
            rbFamilia.Font = Tema.Fuente;
            rbFamilia.AutoSize = true;
            rbFamilia.Checked = true;
            rbFamilia.Location = new Point(14, 52);
            rbFamilia.CheckedChanged += CambioTipoBeneficiario;
            tarjeta.Controls.Add(rbFamilia);

            rbInstitucion = new RadioButton();
            rbInstitucion.Text = "Una institución (hogar, comedor...)";
            rbInstitucion.Font = Tema.Fuente;
            rbInstitucion.AutoSize = true;
            rbInstitucion.Location = new Point(140, 52);
            tarjeta.Controls.Add(rbInstitucion);

            txtBuscar = Tema.Caja(270);
            txtBuscar.Location = new Point(14, 88);
            txtBuscar.MaxLength = 100;
            Tema.AlPresionarEnter(txtBuscar, BuscarFamilia);
            tarjeta.Controls.Add(txtBuscar);

            btnBuscar = Tema.BotonPrincipal("Buscar", 110);
            btnBuscar.Location = new Point(296, 84);
            btnBuscar.Click += BuscarFamilia;
            tarjeta.Controls.Add(btnBuscar);

            dgvFamilias = Tema.Grilla();
            dgvFamilias.Location = new Point(14, 130);
            dgvFamilias.Size = new Size(392, 190);
            dgvFamilias.SelectionChanged += delegate { ActualizarBeneficiario(); };
            tarjeta.Controls.Add(dgvFamilias);

            int y = 334;
            cboInstitucion = Tema.Combo(260);
            cboInstitucion.Enabled = false;
            cboInstitucion.SelectedIndexChanged += delegate { ActualizarBeneficiario(); };
            Tema.Fila(tarjeta, "Institución", cboInstitucion, ref y);

            cboEmergencia = Tema.Combo(260);
            Tema.Fila(tarjeta, "Emergencia", cboEmergencia, ref y);

            txtObservacion = Tema.Caja(260);
            txtObservacion.MaxLength = 200;
            Tema.Fila(tarjeta, "Observación", txtObservacion, ref y);

            lblBeneficiario = Tema.Nota("Beneficiario: (ninguno seleccionado)", 392);
            lblBeneficiario.Font = Tema.FuenteNegrita;
            lblBeneficiario.ForeColor = Tema.Rojo;
            lblBeneficiario.Size = new Size(392, 66);
            lblBeneficiario.Location = new Point(14, y + 6);
            tarjeta.Controls.Add(lblBeneficiario);
        }

        private void CrearProductos()
        {
            Panel tarjeta = Tema.Tarjeta("2. ¿Qué se entrega?", 460, 60, 540, 590);
            Controls.Add(tarjeta);
            int y = 52;

            cboArticulo = Tema.Combo(300);
            cboArticulo.SelectedIndexChanged += delegate { CargarLotes(); };
            Tema.Fila(tarjeta, "Artículo", cboArticulo, ref y);

            lblDisponible = Tema.Nota("Elija un artículo para ver los lotes de su sucursal.", 512);
            lblDisponible.Location = new Point(14, y);
            tarjeta.Controls.Add(lblDisponible);
            y += 24;

            dgvLotes = Tema.Grilla();
            dgvLotes.Location = new Point(14, y);
            dgvLotes.Size = new Size(512, 130);
            tarjeta.Controls.Add(dgvLotes);
            y += 142;

            nudCantidad = Tema.Numero(120, 2, 100000);
            Tema.Fila(tarjeta, "Cantidad", nudCantidad, ref y);

            Button btnAgregar = Tema.BotonSecundario("Agregar a la lista", 180);
            btnAgregar.Location = new Point(270, y - 38);
            btnAgregar.Click += AgregarALista;
            tarjeta.Controls.Add(btnAgregar);

            Button btnQuitar = Tema.BotonSecundario("Quitar", 68);
            btnQuitar.Location = new Point(458, y - 38);
            btnQuitar.Font = Tema.FuentePequena;
            btnQuitar.Click += QuitarDeLista;
            tarjeta.Controls.Add(btnQuitar);
            y += 6;

            tablaLista = new DataTable();
            tablaLista.Columns.Add("Id Lote", typeof(int));
            tablaLista.Columns.Add("Id Artículo", typeof(int));
            tablaLista.Columns.Add("Artículo", typeof(string));
            tablaLista.Columns.Add("Cantidad", typeof(decimal));
            tablaLista.Columns.Add("Unidad", typeof(string));
            tablaLista.Columns.Add("Vence el", typeof(DateTime));

            dgvLista = Tema.Grilla();
            dgvLista.Location = new Point(14, y);
            dgvLista.Size = new Size(512, 170);
            Tema.OcultarColumna(dgvLista, "Id Artículo");
            dgvLista.DataSource = tablaLista;
            tarjeta.Controls.Add(dgvLista);
            y += 182;

            Button btnRegistrar = Tema.BotonPrincipal("Registrar entrega", 512);
            btnRegistrar.Location = new Point(14, y);
            btnRegistrar.Click += RegistrarEntrega;
            tarjeta.Controls.Add(btnRegistrar);
        }

        private void CargarCombos()
        {
            try
            {
                Tema.LlenarCombo(cboInstitucion, BaseDatos.Consultar("sp_ListarInstituciones", BaseDatos.Entero("@IdDepartamento", Sesion.IdDepartamento)),
                    "Id Institución", "Institución", null);
                Tema.LlenarCombo(cboEmergencia, BaseDatos.Consultar("sp_EmergenciasActivas", BaseDatos.Entero("@IdDepartamento", Sesion.IdDepartamento)),
                    "Id Emergencia", "Emergencia", "(Atención regular)");
                Tema.LlenarCombo(cboArticulo, BaseDatos.Consultar("sp_ListarArticulos"), "Id Artículo", "Artículo", null);
            }
            catch (Exception ex)
            {
                Mensaje.Error(ex);
            }
        }

        private void CambioTipoBeneficiario(object sender, EventArgs e)
        {
            bool familia = rbFamilia.Checked;
            txtBuscar.Enabled = familia;
            btnBuscar.Enabled = familia;
            dgvFamilias.Enabled = familia;
            cboInstitucion.Enabled = !familia;
            ActualizarBeneficiario();
        }

        private void BuscarFamilia(object sender, EventArgs e)
        {
            if (txtBuscar.Text.Trim() == "")
            {
                Mensaje.Aviso("Escriba un nombre, apellido o carnet.");
                return;
            }
            try
            {
                DataTable tabla = BaseDatos.Consultar("sp_BuscarFamilias",
                    BaseDatos.Texto("@Texto", 100, txtBuscar.Text),
                    BaseDatos.Entero("@IdDepartamento", Sesion.IdDepartamento));
                dgvFamilias.DataSource = tabla;
                ActualizarBeneficiario();
                if (tabla.Rows.Count == 0)
                {
                    Mensaje.Aviso("No se encontró ninguna familia de " + Sesion.Departamento + " con ese dato.\nSi es nueva, regístrela primero en el módulo Familias.");
                }
            }
            catch (Exception ex)
            {
                Mensaje.Error(ex);
            }
        }

        // Consulta cuándo recibió ayuda la familia por última vez, para avisar ANTES de armar la lista
        // si todavía no pasaron los 7 días que exige la regla.
        private void ConsultarUltimaAyuda(int idFamilia)
        {
            if (idFamilia == idFamiliaConsultada)
            {
                return;
            }
            idFamiliaConsultada = idFamilia;
            textoUltimaAyuda = "";
            familiaBloqueada = false;
            try
            {
                DataTable historial = BaseDatos.Consultar("sp_HistorialFamilia", BaseDatos.Entero("@IdFamilia", idFamilia));
                if (historial.Rows.Count == 0)
                {
                    textoUltimaAyuda = "Todavía no recibió ayuda.";
                    return;
                }
                DateTime ultima = Convert.ToDateTime(historial.Rows[0]["Fecha de Entrega"]);
                int dias = (DateTime.Today - ultima.Date).Days;
                if (dias < 7)
                {
                    familiaBloqueada = true;
                    textoUltimaAyuda = "Recibió ayuda hace " + dias + " día(s). Podrá recibir de nuevo desde el " +
                                       ultima.Date.AddDays(7).ToString("dd/MM/yyyy", CultureInfo.InvariantCulture) + ".";
                }
                else
                {
                    textoUltimaAyuda = "Última ayuda: hace " + dias + " día(s).";
                }
            }
            catch (Exception)
            {
                // Es solo un dato informativo: si falla, la regla igual se controla al registrar.
                idFamiliaConsultada = 0;
            }
        }

        private void ActualizarBeneficiario()
        {
            if (rbFamilia.Checked)
            {
                object id = Tema.ValorFila(dgvFamilias, "Id Familia");
                if (id == null)
                {
                    lblBeneficiario.ForeColor = Tema.Rojo;
                    lblBeneficiario.Text = "Beneficiario: (ninguna familia seleccionada)";
                }
                else
                {
                    ConsultarUltimaAyuda(Convert.ToInt32(id));
                    lblBeneficiario.ForeColor = familiaBloqueada ? Tema.Rojo : Tema.Verde;
                    lblBeneficiario.Text = "Beneficiario: familia N.º " + id + " · " + Tema.ValorFila(dgvFamilias, "Integrante") +
                                           "\nPrioridad: " + Tema.ValorFila(dgvFamilias, "Prioridad") +
                                           "\n" + textoUltimaAyuda;
                }
            }
            else if (cboInstitucion.SelectedValue == null || cboInstitucion.SelectedValue is DataRowView)
            {
                lblBeneficiario.ForeColor = Tema.Rojo;
                lblBeneficiario.Text = "Beneficiario: (ninguna institución seleccionada)";
            }
            else
            {
                lblBeneficiario.ForeColor = Tema.Verde;
                lblBeneficiario.Text = "Beneficiario: " + cboInstitucion.Text;
            }
        }

        private void CargarLotes()
        {
            if (cboArticulo.SelectedValue == null || cboArticulo.SelectedValue is DataRowView)
            {
                return;
            }
            try
            {
                DataTable lotes = BaseDatos.Consultar("sp_LotesDisponibles",
                    BaseDatos.Entero("@IdSucursal", Sesion.IdSucursal),
                    BaseDatos.Entero("@IdArticulo", cboArticulo.SelectedValue));
                dgvLotes.DataSource = lotes;
                MostrarDisponible();
            }
            catch (Exception ex)
            {
                Mensaje.Error(ex);
            }
        }

        private DataRow FilaDeLista(int idLote)
        {
            foreach (DataRow fila in tablaLista.Rows)
            {
                if (Convert.ToInt32(fila["Id Lote"]) == idLote)
                {
                    return fila;
                }
            }
            return null;
        }

        // Lo que queda de un lote después de descontar lo que ya está anotado en la lista.
        private decimal LibreEnLote(DataRow lote)
        {
            DataRow enLista = FilaDeLista(Convert.ToInt32(lote["Id Lote"]));
            decimal usado = enLista == null ? 0 : Convert.ToDecimal(enLista["Cantidad"]);
            return Convert.ToDecimal(lote["Cantidad Disponible"]) - usado;
        }

        private void MostrarDisponible()
        {
            DataTable lotes = dgvLotes.DataSource as DataTable;
            if (lotes == null || lotes.Rows.Count == 0)
            {
                lblDisponible.ForeColor = Tema.Rojo;
                lblDisponible.Text = "Su sucursal no tiene este artículo. Puede pedirlo a otra sucursal en Transferencias.";
                return;
            }
            decimal libre = 0;
            foreach (DataRow lote in lotes.Rows)
            {
                libre += Math.Max(0, LibreEnLote(lote));
            }
            lblDisponible.ForeColor = Tema.TextoSuave;
            lblDisponible.Text = "Quedan " + libre.ToString("#,##0.##") + " " + lotes.Rows[0]["Unidad"] + " por anotar en " + lotes.Rows.Count +
                                 " lote(s). Se toma primero del que vence antes.";
        }

        // Reparte la cantidad pedida entre los lotes, empezando por el que vence antes
        // (los lotes ya vienen en ese orden desde la base de datos).
        private void AgregarALista(object sender, EventArgs e)
        {
            DataTable lotes = dgvLotes.DataSource as DataTable;
            if (cboArticulo.SelectedValue == null || lotes == null || lotes.Rows.Count == 0)
            {
                Mensaje.Aviso("Su sucursal no tiene lotes de este artículo. Puede pedirlo a otra sucursal en Transferencias.");
                return;
            }
            if (nudCantidad.Value <= 0)
            {
                Mensaje.Aviso("La cantidad debe ser mayor a cero.");
                nudCantidad.Focus();
                return;
            }

            decimal libre = 0;
            foreach (DataRow lote in lotes.Rows)
            {
                libre += Math.Max(0, LibreEnLote(lote));
            }
            if (nudCantidad.Value > libre)
            {
                Mensaje.Aviso("Su sucursal solo tiene " + libre.ToString("#,##0.##") + " " + lotes.Rows[0]["Unidad"] +
                              " de este artículo sin anotar en la lista.\nEntregue esa cantidad o pida el resto en Transferencias.");
                return;
            }

            int idArticulo = Convert.ToInt32(cboArticulo.SelectedValue);
            decimal falta = nudCantidad.Value;
            foreach (DataRow lote in lotes.Rows)
            {
                if (falta <= 0)
                {
                    break;
                }
                decimal queda = LibreEnLote(lote);
                if (queda <= 0)
                {
                    continue;
                }
                decimal tomar = Math.Min(queda, falta);
                DataRow enLista = FilaDeLista(Convert.ToInt32(lote["Id Lote"]));
                if (enLista != null)
                {
                    enLista["Cantidad"] = Convert.ToDecimal(enLista["Cantidad"]) + tomar;
                }
                else
                {
                    DataRow fila = tablaLista.NewRow();
                    fila["Id Lote"] = lote["Id Lote"];
                    fila["Id Artículo"] = idArticulo;
                    fila["Artículo"] = lote["Artículo"];
                    fila["Cantidad"] = tomar;
                    fila["Unidad"] = lote["Unidad"];
                    fila["Vence el"] = lote["Fecha de Vencimiento"];
                    tablaLista.Rows.Add(fila);
                }
                falta -= tomar;
            }
            nudCantidad.Value = 0;
            MostrarDisponible();
        }

        // Quita de la lista el artículo completo (todos sus lotes), para no dejar anotado
        // un lote que vence después sin el que vence antes.
        private void QuitarDeLista(object sender, EventArgs e)
        {
            if (dgvLista.CurrentRow == null)
            {
                return;
            }
            DataRowView vista = dgvLista.CurrentRow.DataBoundItem as DataRowView;
            if (vista == null)
            {
                return;
            }
            int idArticulo = Convert.ToInt32(vista.Row["Id Artículo"]);
            for (int i = tablaLista.Rows.Count - 1; i >= 0; i--)
            {
                if (Convert.ToInt32(tablaLista.Rows[i]["Id Artículo"]) == idArticulo)
                {
                    tablaLista.Rows.RemoveAt(i);
                }
            }
            MostrarDisponible();
        }

        private void RegistrarEntrega(object sender, EventArgs e)
        {
            bool esFamilia = rbFamilia.Checked;
            object idFamilia = Tema.ValorFila(dgvFamilias, "Id Familia");
            if (esFamilia && idFamilia == null)
            {
                Mensaje.Aviso("Busque y seleccione la familia que recibe la ayuda.");
                return;
            }
            if (!esFamilia && (cboInstitucion.SelectedValue == null || cboInstitucion.SelectedValue is DataRowView))
            {
                Mensaje.Aviso("Elija la institución que recibe la ayuda.");
                return;
            }
            if (tablaLista.Rows.Count == 0)
            {
                Mensaje.Aviso("Agregue al menos un producto a la lista.");
                return;
            }
            if (esFamilia)
            {
                ConsultarUltimaAyuda(Convert.ToInt32(idFamilia));
                if (familiaBloqueada)
                {
                    Mensaje.Aviso("Esta familia todavía no puede recibir ayuda.\n\n" + textoUltimaAyuda);
                    return;
                }
            }

            string destinatario = esFamilia
                ? "la familia N.º " + idFamilia + " (" + Tema.ValorFila(dgvFamilias, "Integrante") + ")"
                : cboInstitucion.Text;
            if (!Mensaje.Confirmar("¿Registrar la entrega de " + tablaLista.Rows.Count + " lote(s) a " + destinatario + "?\n\nUna entrega registrada no se puede anular."))
            {
                return;
            }

            try
            {
                object idInstitucion = cboInstitucion.SelectedValue;
                object idEmergencia = Tema.ValorCombo(cboEmergencia);
                string observacion = txtObservacion.Text;
                int idEntrega = 0;

                BaseDatos.EnTransaccion(delegate (SqlConnection conexion, SqlTransaction transaccion)
                {
                    object id;
                    if (esFamilia)
                    {
                        id = BaseDatos.Escalar(conexion, transaccion, "sp_RegistrarEntregaFamilia",
                            BaseDatos.Entero("@IdFamilia", idFamilia),
                            BaseDatos.Entero("@IdUsuario", Sesion.IdUsuario),
                            BaseDatos.Entero("@IdEmergencia", idEmergencia),
                            BaseDatos.Texto("@Observacion", 200, observacion));
                    }
                    else
                    {
                        id = BaseDatos.Escalar(conexion, transaccion, "sp_RegistrarEntregaInstitucion",
                            BaseDatos.Entero("@IdInstitucion", idInstitucion),
                            BaseDatos.Entero("@IdUsuario", Sesion.IdUsuario),
                            BaseDatos.Entero("@IdEmergencia", idEmergencia),
                            BaseDatos.Texto("@Observacion", 200, observacion));
                    }
                    idEntrega = Convert.ToInt32(id);

                    foreach (DataRow fila in tablaLista.Rows)
                    {
                        BaseDatos.Ejecutar(conexion, transaccion, "sp_AgregarArticuloEntrega",
                            BaseDatos.Entero("@IdEntrega", idEntrega),
                            BaseDatos.Entero("@IdLote", fila["Id Lote"]),
                            BaseDatos.Decimal("@Cantidad", Convert.ToDecimal(fila["Cantidad"])));
                    }
                });

                Mensaje.Exito("Entrega N.º " + idEntrega + " registrada correctamente.");
                tablaLista.Rows.Clear();
                txtObservacion.Clear();
                idFamiliaConsultada = 0;
                ActualizarBeneficiario();
                CargarLotes();
            }
            catch (Exception ex)
            {
                Mensaje.Error(ex);
                // El stock pudo cambiar mientras se armaba la lista: se vuelve a leer para mostrar lo real.
                CargarLotes();
            }
        }
    }
}
