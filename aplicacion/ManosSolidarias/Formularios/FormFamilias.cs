using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace ManosSolidarias
{
    public class FormFamilias : FormBase
    {
        private int idFamilia;

        private Label lblDireccion;
        private Button btnModificarFamilia;
        private Button btnEliminarFamilia;

        private Label lblFamilia;
        private TextBox txtNombres;
        private TextBox txtApellidos;
        private TextBox txtDocumento;
        private DateTimePicker dtpNacimiento;
        private ComboBox cboSexo;
        private CheckBox chkJefe;
        private CheckBox chkEnfermedad;
        private CheckBox chkDiscapacidad;

        private TextBox txtBuscar;
        private Button btnAjustar;
        private bool mostrandoPorAtender;
        private bool cargandoLista;
        private string carnetRevisado = "";
        private DataGridView dgvFamilias;
        private DataGridView dgvIntegrantes;
        private DataGridView dgvHistorial;

        public FormFamilias() : base("Familias beneficiarias")
        {
            CrearRegistroFamilia();
            CrearRegistroIntegrante();
            CrearBusqueda();
            CrearDetalle();

            TerminarDiseno();
        }

        private void CrearRegistroFamilia()
        {
            Panel tarjeta = Tema.Tarjeta("1. Familia", 20, 60, 420, 216);
            Controls.Add(tarjeta);

            // La dirección ahora es detallada (zona, calle, número y si vive en casa o en departamento),
            // por eso se pide en una ventana aparte que muestra los datos que corresponden a cada caso.
            Button btnRegistrar = Tema.BotonPrincipal("Registrar familia nueva", 392);
            btnRegistrar.Location = new Point(14, 52);
            btnRegistrar.Click += RegistrarFamilia;
            tarjeta.Controls.Add(btnRegistrar);

            lblDireccion = Tema.Nota("Seleccione una familia para ver su dirección.", 392);
            lblDireccion.Height = 62;
            lblDireccion.ForeColor = Tema.Texto;
            lblDireccion.Location = new Point(14, 98);
            tarjeta.Controls.Add(lblDireccion);

            btnModificarFamilia = Tema.BotonSecundario("Modificar datos", 190);
            btnModificarFamilia.Location = new Point(14, 166);
            btnModificarFamilia.Click += ModificarFamilia;
            tarjeta.Controls.Add(btnModificarFamilia);

            btnEliminarFamilia = Tema.BotonSecundario("Eliminar familia", 190);
            btnEliminarFamilia.Location = new Point(216, 166);
            btnEliminarFamilia.Visible = Sesion.EsSupervisorOSuperior;
            btnEliminarFamilia.Click += EliminarFamilia;
            tarjeta.Controls.Add(btnEliminarFamilia);
        }

        private void CrearRegistroIntegrante()
        {
            Panel tarjeta = Tema.Tarjeta("2. Agregar integrante", 20, 288, 420, 376);
            Controls.Add(tarjeta);

            lblFamilia = Tema.Nota("Primero registre o seleccione una familia.", 390);
            lblFamilia.Font = Tema.FuenteNegrita;
            lblFamilia.ForeColor = Tema.Rojo;
            lblFamilia.Location = new Point(14, 48);
            tarjeta.Controls.Add(lblFamilia);

            int y = 80;
            txtNombres = Tema.Caja(260);
            txtNombres.MaxLength = 60;
            Tema.Fila(tarjeta, "Nombres", txtNombres, ref y);

            txtApellidos = Tema.Caja(260);
            txtApellidos.MaxLength = 80;
            Tema.Fila(tarjeta, "Apellidos", txtApellidos, ref y);

            txtDocumento = Tema.Caja(160);
            txtDocumento.MaxLength = 20;
            // Si el carnet ya existe en la base, se avisa y se ofrece ir a esa familia en vez de volver a registrarlo.
            txtDocumento.Leave += RevisarCarnet;
            Tema.Fila(tarjeta, "Carnet (CI)", txtDocumento, ref y);

            dtpNacimiento = Tema.Fecha(160);
            dtpNacimiento.MaxDate = DateTime.Today;
            Tema.Fila(tarjeta, "Nacimiento", dtpNacimiento, ref y);

            cboSexo = Tema.Combo(160);
            cboSexo.Items.Add("Femenino");
            cboSexo.Items.Add("Masculino");
            cboSexo.SelectedIndex = 0;
            Tema.Fila(tarjeta, "Sexo", cboSexo, ref y);

            chkJefe = Tema.Casilla("Jefe de hogar");
            chkJefe.Location = new Point(14, y);
            tarjeta.Controls.Add(chkJefe);

            chkEnfermedad = Tema.Casilla("Enfermedad");
            chkEnfermedad.Location = new Point(150, y);
            tarjeta.Controls.Add(chkEnfermedad);

            chkDiscapacidad = Tema.Casilla("Discapacidad");
            chkDiscapacidad.Location = new Point(275, y);
            tarjeta.Controls.Add(chkDiscapacidad);

            Label nota = Tema.Nota("Solo se marca si tiene una enfermedad; no se guarda el diagnóstico.", 390);
            nota.Location = new Point(14, y + 28);
            tarjeta.Controls.Add(nota);

            Button btnAgregar = Tema.BotonPrincipal("Agregar integrante", 260);
            btnAgregar.Location = new Point(142, y + 58);
            btnAgregar.Click += AgregarIntegrante;
            tarjeta.Controls.Add(btnAgregar);
        }

        private void CrearBusqueda()
        {
            Panel tarjeta = Tema.Tarjeta("Buscar familia", 460, 60, 540, 316);
            Controls.Add(tarjeta);

            txtBuscar = Tema.Caja(250);
            txtBuscar.Location = new Point(14, 54);
            txtBuscar.MaxLength = 100;
            Tema.AlPresionarEnter(txtBuscar, Buscar);
            tarjeta.Controls.Add(txtBuscar);

            Button btnBuscar = Tema.BotonPrincipal("Buscar", 100);
            btnBuscar.Location = new Point(274, 50);
            btnBuscar.Click += Buscar;
            tarjeta.Controls.Add(btnBuscar);

            Button btnPorAtender = Tema.BotonSecundario("Por atender", 140);
            btnPorAtender.Location = new Point(384, 50);
            btnPorAtender.Click += MostrarPorAtender;
            tarjeta.Controls.Add(btnPorAtender);

            Label nota = Tema.Nota("Busque por nombre, apellido o carnet. Haga clic en una fila para seleccionarla.", 510);
            nota.Location = new Point(14, 92);
            tarjeta.Controls.Add(nota);

            dgvFamilias = Tema.Grilla();
            dgvFamilias.Location = new Point(14, 116);
            dgvFamilias.Size = new Size(512, 186);
            dgvFamilias.SelectionChanged += SeleccionarFamilia;
            dgvFamilias.CellClick += delegate (object s, DataGridViewCellEventArgs e)
            {
                // Permite volver a elegir la fila que ya estaba marcada (por ejemplo, después de registrar otra familia).
                object valor = Tema.ValorFila(dgvFamilias, "Id Familia");
                if (e.RowIndex >= 0 && valor != null && Convert.ToInt32(valor) != idFamilia)
                {
                    SeleccionarFamilia(null, null);
                }
            };
            tarjeta.Controls.Add(dgvFamilias);
        }

        private void CrearDetalle()
        {
            Panel tarjeta = Tema.Tarjeta("Detalle de la familia", 460, 388, 540, 276);
            Controls.Add(tarjeta);

            btnAjustar = Tema.BotonSecundario("Ajustar prioridad", 170);
            btnAjustar.Height = 30;
            btnAjustar.Font = Tema.FuentePequena;
            btnAjustar.Location = new Point(356, 6);
            btnAjustar.Visible = Sesion.EsSupervisorOSuperior;
            btnAjustar.Click += AjustarPrioridad;
            tarjeta.Controls.Add(btnAjustar);

            TabControl pestanas = new PestanasPlanas();
            pestanas.Location = new Point(14, 50);
            pestanas.Size = new Size(512, 180);

            Button btnModificarIntegrante = Tema.BotonSecundario("Modificar integrante", 180);
            btnModificarIntegrante.Height = 30;
            btnModificarIntegrante.Font = Tema.FuentePequena;
            btnModificarIntegrante.Location = new Point(14, 238);
            btnModificarIntegrante.Click += ModificarIntegrante;
            tarjeta.Controls.Add(btnModificarIntegrante);

            Button btnEliminarIntegrante = Tema.BotonSecundario("Eliminar integrante", 180);
            btnEliminarIntegrante.Height = 30;
            btnEliminarIntegrante.Font = Tema.FuentePequena;
            btnEliminarIntegrante.Location = new Point(202, 238);
            btnEliminarIntegrante.Visible = Sesion.EsSupervisorOSuperior;
            btnEliminarIntegrante.Click += EliminarIntegrante;
            tarjeta.Controls.Add(btnEliminarIntegrante);

            TabPage paginaIntegrantes = new TabPage("Integrantes");
            dgvIntegrantes = Tema.Grilla();
            Tema.OcultarColumna(dgvIntegrantes, "Id Integrante");
            dgvIntegrantes.Dock = DockStyle.Fill;
            paginaIntegrantes.Controls.Add(dgvIntegrantes);
            pestanas.TabPages.Add(paginaIntegrantes);

            TabPage paginaHistorial = new TabPage("Ayuda recibida");
            dgvHistorial = Tema.Grilla();
            dgvHistorial.Dock = DockStyle.Fill;
            paginaHistorial.Controls.Add(dgvHistorial);
            pestanas.TabPages.Add(paginaHistorial);

            tarjeta.Controls.Add(pestanas);
        }

        public override void IrATarea(string tarea)
        {
            if (tarea == "PorAtender")
            {
                MostrarPorAtender(null, null);
            }
        }

        // Busca el carnet en la base. Si la persona ya está registrada no hace falta volver a escribir sus datos.
        private void RevisarCarnet(object sender, EventArgs e)
        {
            string carnet = txtDocumento.Text.Trim().ToUpper();
            if (carnet.Length < 5 || carnet == carnetRevisado)
            {
                return;
            }
            carnetRevisado = carnet;

            try
            {
                DataTable encontrados = BaseDatos.Consultar("sp_BuscarFamilias",
                    BaseDatos.Texto("@Texto", 100, carnet),
                    BaseDatos.Entero("@IdDepartamento", DBNull.Value));
                foreach (DataRow fila in encontrados.Rows)
                {
                    if (fila["Documento"].ToString().Trim().ToUpper() != carnet)
                    {
                        continue;
                    }
                    if (Mensaje.Confirmar("El carnet " + carnet + " ya está registrado:\n\n" + fila["Integrante"]
                        + "\nFamilia N.º " + fila["Id Familia"] + " · " + fila["Comunidad"]
                        + "\n\nNo hace falta volver a registrarlo. ¿Desea ver esa familia?"))
                    {
                        txtNombres.Clear();
                        txtApellidos.Clear();
                        txtDocumento.Clear();
                        carnetRevisado = "";
                        txtBuscar.Text = carnet;
                        Buscar(null, null);
                    }
                    return;
                }
            }
            catch (Exception ex)
            {
                Mensaje.Error(ex);
            }
        }

        private void RegistrarFamilia(object sender, EventArgs e)
        {
            // La ventana pregunta si la familia vive en Casa o en Departamento y muestra los datos de cada caso.
            int idNueva;
            if (!Operaciones.Nuevo(this, Catalogo.Familias(), null, out idNueva) || idNueva == 0)
            {
                return;
            }

            idFamilia = idNueva;
            // Se desmarca la lista sin que eso vuelva a elegir la familia anterior.
            cargandoLista = true;
            dgvFamilias.ClearSelection();
            cargandoLista = false;
            chkJefe.Checked = true;
            CargarDetalle();
            Mensaje.Exito("Familia registrada con el N.º " + idFamilia + ".\nAhora agregue a sus integrantes, empezando por el jefe de hogar.");
            txtNombres.Focus();
        }

        private void ModificarFamilia(object sender, EventArgs e)
        {
            if (idFamilia == 0)
            {
                Mensaje.Aviso("Primero seleccione una familia en la lista.");
                return;
            }
            if (Operaciones.Modificar(this, Catalogo.Familias(), idFamilia, null, null))
            {
                CargarDetalle();
                RecargarLista();
            }
        }

        private void EliminarFamilia(object sender, EventArgs e)
        {
            if (idFamilia == 0)
            {
                Mensaje.Aviso("Primero seleccione una familia en la lista.");
                return;
            }

            string resumen = lblFamilia.Text + "\r\n" + lblDireccion.Text
                + "\r\n\r\nSe eliminarán también todos sus integrantes.";
            if (!Operaciones.Eliminar(this, Catalogo.Familias(), idFamilia, resumen))
            {
                return;
            }

            idFamilia = 0;
            dgvIntegrantes.DataSource = null;
            dgvHistorial.DataSource = null;
            lblFamilia.Text = "Primero registre o seleccione una familia.";
            lblDireccion.Text = "Seleccione una familia para ver su dirección.";

            // Se vuelve a cargar la lista para que la familia eliminada ya no aparezca.
            try
            {
                if (mostrandoPorAtender)
                {
                    MostrarFamilias(BaseDatos.Consultar("sp_FamiliasPorAtender",
                        BaseDatos.Entero("@IdDepartamento", Sesion.IdDepartamento)), 0);
                }
                else if (txtBuscar.Text.Trim() != "" && dgvFamilias.DataSource != null)
                {
                    MostrarFamilias(ConsultarBusqueda(), 0);
                }
            }
            catch (Exception ex)
            {
                Mensaje.Error(ex);
            }
        }

        private void ModificarIntegrante(object sender, EventArgs e)
        {
            object idIntegrante = Tema.ValorFila(dgvIntegrantes, "Id Integrante");
            if (idFamilia == 0 || idIntegrante == null)
            {
                Mensaje.Aviso("Primero seleccione un integrante en la pestaña Integrantes.");
                return;
            }
            if (Operaciones.Modificar(this, Catalogo.Integrantes(), Convert.ToInt32(idIntegrante), idFamilia, null))
            {
                CargarDetalle();
                // Cambiar la edad o la salud de un integrante puede cambiar el puntaje de la familia.
                RecargarLista();
            }
        }

        private void EliminarIntegrante(object sender, EventArgs e)
        {
            object idIntegrante = Tema.ValorFila(dgvIntegrantes, "Id Integrante");
            if (idFamilia == 0 || idIntegrante == null)
            {
                Mensaje.Aviso("Primero seleccione un integrante en la pestaña Integrantes.");
                return;
            }

            string resumen = "Integrante: " + Tema.ValorFila(dgvIntegrantes, "Integrante")
                + "\r\nDocumento: " + Tema.ValorFila(dgvIntegrantes, "Documento")
                + "\r\nFamilia N.º " + idFamilia;
            if (Operaciones.Eliminar(this, Catalogo.Integrantes(), Convert.ToInt32(idIntegrante), resumen))
            {
                CargarDetalle();
                RecargarLista();
            }
        }

        // Arma el texto de la dirección detallada de la familia elegida.
        private void MostrarDireccion()
        {
            DataTable datos = BaseDatos.Consultar("sp_ObtenerFamilia", BaseDatos.Entero("@IdFamilia", idFamilia));
            if (datos.Rows.Count == 0)
            {
                lblDireccion.Text = "";
                return;
            }

            DataRow f = datos.Rows[0];
            string texto = "Zona " + f["Zona"] + ", " + f["Calle"] + " N.º " + f["NumeroPuerta"];
            if (Convert.ToString(f["TipoInmueble"]) == "Departamento")
            {
                texto += "\nDepartamento: " + f["NombreEdificio"] + ", piso " + f["Piso"] + ", dpto. " + f["NumeroDepartamento"];
            }
            else
            {
                texto += "\nVive en casa";
            }
            if (f["ReferenciaDireccion"] != DBNull.Value)
            {
                texto += " · Ref.: " + f["ReferenciaDireccion"];
            }
            texto += "\nTeléfono: " + (f["Telefono"] == DBNull.Value ? "sin teléfono" : Convert.ToString(f["Telefono"]));
            lblDireccion.Text = texto;
        }

        private void AgregarIntegrante(object sender, EventArgs e)
        {
            if (idFamilia == 0)
            {
                Mensaje.Aviso("Primero registre o seleccione una familia.");
                return;
            }
            if (txtNombres.Text.Trim() == "" || txtApellidos.Text.Trim() == "" || txtDocumento.Text.Trim().Length < 5)
            {
                Mensaje.Aviso("Complete nombres, apellidos y un carnet de al menos 5 caracteres.");
                return;
            }
            if (dtpNacimiento.Value.Date == DateTime.Today
                && !Mensaje.Confirmar("La fecha de nacimiento es la de hoy. ¿Es correcto (recién nacido)?\n\nSi no, elija No y corrija la fecha."))
            {
                dtpNacimiento.Focus();
                return;
            }
            if (chkJefe.Checked && dtpNacimiento.Value.Date > DateTime.Today.AddYears(-14)
                && !Mensaje.Confirmar("Está marcando como jefe de hogar a una persona menor de 14 años. ¿Desea continuar?"))
            {
                return;
            }

            try
            {
                BaseDatos.Escalar("sp_RegistrarIntegrante",
                    BaseDatos.Entero("@IdFamilia", idFamilia),
                    BaseDatos.Texto("@Nombres", 60, txtNombres.Text),
                    BaseDatos.Texto("@Apellidos", 80, txtApellidos.Text),
                    BaseDatos.Texto("@Documento", 20, txtDocumento.Text.ToUpper()),
                    BaseDatos.Fecha("@FechaNacimiento", dtpNacimiento.Value.Date),
                    BaseDatos.Texto("@Sexo", 1, cboSexo.SelectedIndex == 0 ? "F" : "M"),
                    BaseDatos.Bit("@EsJefeHogar", chkJefe.Checked),
                    BaseDatos.Bit("@TieneEnfermedad", chkEnfermedad.Checked),
                    BaseDatos.Bit("@TieneDiscapacidad", chkDiscapacidad.Checked),
                    BaseDatos.Entero("@IdUsuario", Sesion.IdUsuario));

                txtNombres.Clear();
                txtApellidos.Clear();
                txtDocumento.Clear();
                dtpNacimiento.Value = DateTime.Today;
                chkJefe.Checked = false;
                chkEnfermedad.Checked = false;
                chkDiscapacidad.Checked = false;
                CargarDetalle();
                // El nuevo integrante puede cambiar el puntaje: se refresca la lista sin perder la familia elegida.
                RecargarLista();
                txtNombres.Focus();
            }
            catch (Exception ex)
            {
                Mensaje.Error(ex);
            }
        }

        private void Buscar(object sender, EventArgs e)
        {
            if (txtBuscar.Text.Trim() == "")
            {
                Mensaje.Aviso("Escriba un nombre, apellido o carnet para buscar.");
                return;
            }
            try
            {
                mostrandoPorAtender = false;
                DataTable tabla = ConsultarBusqueda();
                MostrarFamilias(tabla, 0);
                if (tabla.Rows.Count == 0)
                {
                    Mensaje.Aviso("No se encontró ninguna familia de " + Sesion.Departamento + " con ese dato.\nSi es una familia nueva, regístrela en el paso 1.");
                }
            }
            catch (Exception ex)
            {
                Mensaje.Error(ex);
            }
        }

        private void MostrarPorAtender(object sender, EventArgs e)
        {
            try
            {
                mostrandoPorAtender = true;
                DataTable tabla = BaseDatos.Consultar("sp_FamiliasPorAtender",
                    BaseDatos.Entero("@IdDepartamento", Sesion.IdDepartamento));
                MostrarFamilias(tabla, 0);
                if (tabla.Rows.Count == 0)
                {
                    Mensaje.Exito("No hay familias pendientes de atención en " + Sesion.Departamento + ".");
                }
            }
            catch (Exception ex)
            {
                Mensaje.Error(ex);
            }
        }

        private DataTable ConsultarBusqueda()
        {
            return BaseDatos.Consultar("sp_BuscarFamilias",
                BaseDatos.Texto("@Texto", 100, txtBuscar.Text),
                BaseDatos.Entero("@IdDepartamento", Sesion.IdDepartamento));
        }

        // Muestra la lista y, si se indica una familia, la deja marcada (así un refresco no cambia la familia elegida).
        private void MostrarFamilias(DataTable tabla, int idASeleccionar)
        {
            cargandoLista = true;
            try
            {
                dgvFamilias.DataSource = tabla;
                if (idASeleccionar != 0)
                {
                    dgvFamilias.ClearSelection();
                    foreach (DataGridViewRow fila in dgvFamilias.Rows)
                    {
                        if (Convert.ToInt32(fila.Cells["Id Familia"].Value) == idASeleccionar)
                        {
                            dgvFamilias.CurrentCell = fila.Cells["Id Familia"];
                            fila.Selected = true;
                            break;
                        }
                    }
                }
            }
            finally
            {
                cargandoLista = false;
            }

            if (idASeleccionar == 0)
            {
                SeleccionarFamilia(null, null);
            }
        }

        private void RecargarLista()
        {
            try
            {
                if (mostrandoPorAtender)
                {
                    MostrarFamilias(BaseDatos.Consultar("sp_FamiliasPorAtender",
                        BaseDatos.Entero("@IdDepartamento", Sesion.IdDepartamento)), idFamilia);
                }
                else if (txtBuscar.Text.Trim() != "" && dgvFamilias.DataSource != null)
                {
                    MostrarFamilias(ConsultarBusqueda(), idFamilia);
                }
            }
            catch (Exception ex)
            {
                Mensaje.Error(ex);
            }
        }

        private void SeleccionarFamilia(object sender, EventArgs e)
        {
            if (cargandoLista)
            {
                return;
            }
            object valor = Tema.ValorFila(dgvFamilias, "Id Familia");
            if (valor == null)
            {
                return;
            }
            idFamilia = Convert.ToInt32(valor);
            CargarDetalle();
        }

        private void AjustarPrioridad(object sender, EventArgs e)
        {
            if (idFamilia == 0)
            {
                Mensaje.Aviso("Primero seleccione una familia en la lista.");
                return;
            }

            // La prioridad solo se conoce si la fila marcada en la lista es la misma familia elegida.
            object idEnLista = Tema.ValorFila(dgvFamilias, "Id Familia");
            object prioridad = idEnLista != null && Convert.ToInt32(idEnLista) == idFamilia ? Tema.ValorFila(dgvFamilias, "Prioridad") : null;
            string textoPrioridad = prioridad == null ? "(familia recién registrada; búsquela para verla)" : prioridad.ToString();

            using (FormAjustarPrioridad ventana = new FormAjustarPrioridad(idFamilia, textoPrioridad))
            {
                if (ventana.ShowDialog(this) != DialogResult.OK)
                {
                    return;
                }
            }

            RecargarLista();
        }

        private void CargarDetalle()
        {
            try
            {
                DataTable integrantes = BaseDatos.Consultar("sp_ListarIntegrantes", BaseDatos.Entero("@IdFamilia", idFamilia));
                dgvIntegrantes.DataSource = integrantes;
                dgvHistorial.DataSource = BaseDatos.Consultar("sp_HistorialFamilia", BaseDatos.Entero("@IdFamilia", idFamilia));
                MostrarDireccion();

                bool tieneJefe = false;
                foreach (DataRow fila in integrantes.Rows)
                {
                    if (Convert.ToBoolean(fila["Jefe de Hogar"]))
                    {
                        tieneJefe = true;
                    }
                }
                string texto = "Familia N.º " + idFamilia + " · " + integrantes.Rows.Count + " integrante(s)";
                if (integrantes.Rows.Count == 0)
                {
                    texto += " · agregue al jefe de hogar";
                }
                else if (!tieneJefe)
                {
                    texto += " · ¡falta el jefe de hogar!";
                }
                lblFamilia.Text = texto;
                // Mientras la familia no tenga jefe de hogar, la casilla queda marcada para el siguiente integrante.
                chkJefe.Checked = !tieneJefe;
            }
            catch (Exception ex)
            {
                Mensaje.Error(ex);
            }
        }
    }
}
