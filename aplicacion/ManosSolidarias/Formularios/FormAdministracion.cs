using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace ManosSolidarias
{
    public class FormAdministracion : FormBase
    {
        private TabControl pestanas;
        private DataGridView dgvInstituciones;

        private ComboBox cboSucursalCampana;
        private TextBox txtCampana;
        private ComboBox cboEmergenciaCampana;
        private DateTimePicker dtpInicioCampana;
        private CheckBox chkFinCampana;
        private DateTimePicker dtpFinCampana;
        private DataGridView dgvCampanas;

        private DataGridView dgvEmergencias;
        private DateTimePicker dtpCierre;
        private Label lblEmergencia;

        private ComboBox cboRol;
        private ComboBox cboSucursalUsuario;
        private TextBox txtUsuario;
        private TextBox txtNombres;
        private TextBox txtApellidos;
        private TextBox txtContrasena;
        private TextBox txtRepetir;
        private CheckBox chkMostrarClave;
        private Label lblRevisionUsuario;
        private DataGridView dgvRoles;

        public FormAdministracion() : base("Administración")
        {
            pestanas = new PestanasPlanas();
            pestanas.Location = new Point(20, 60);
            pestanas.Size = new Size(980, 590);
            pestanas.Font = Tema.Fuente;
            Controls.Add(pestanas);

            CrearInstituciones(NuevaPagina(pestanas, "Instituciones"));
            CrearCampanas(NuevaPagina(pestanas, "Campañas"));
            CrearEmergencias(NuevaPagina(pestanas, "Cerrar emergencias"));
            if (Sesion.EsAdministrador)
            {
                CrearUsuarios(NuevaPagina(pestanas, "Usuarios"));
            }

            BotonCabecera("Exportar a Excel", 150, delegate
            {
                DataGridView[] grillas = { dgvInstituciones, dgvCampanas, dgvEmergencias, dgvRoles };
                string[] nombres = { "Instituciones", "Campanas", "Emergencias", "Roles" };
                int indice = Math.Max(0, Math.Min(pestanas.SelectedIndex, grillas.Length - 1));
                Exportador.GrillaAExcel(grillas[indice], nombres[indice]);
            });
            Load += delegate { CargarTodo(); };

            TerminarDiseno();
        }

        public override void IrATarea(string tarea)
        {
            if (tarea == "Emergencias" && pestanas.TabPages.Count > 2)
            {
                pestanas.SelectedIndex = 2;
            }
        }

        private static TabPage NuevaPagina(TabControl pestanas, string titulo)
        {
            TabPage pagina = new TabPage(titulo);
            pagina.BackColor = Tema.Crema;
            pestanas.TabPages.Add(pagina);
            return pagina;
        }

        private static DataGridView GrillaDerecha(TabPage pagina, string titulo)
        {
            Label lblTitulo = Tema.Nota(titulo, 505);
            lblTitulo.Font = Tema.FuenteNegrita;
            lblTitulo.ForeColor = Tema.PrimarioOscuro;
            lblTitulo.Location = new Point(455, 12);
            pagina.Controls.Add(lblTitulo);

            DataGridView grilla = Tema.Grilla();
            grilla.Location = new Point(455, 40);
            grilla.Size = new Size(505, 506);
            pagina.Controls.Add(grilla);
            return grilla;
        }

        private static object Alcance()
        {
            if (Sesion.EsAdministrador)
            {
                return DBNull.Value;
            }
            return Sesion.IdDepartamento;
        }

        private static string TextoAlcance()
        {
            return Sesion.EsAdministrador ? "todo el país" : Sesion.Departamento;
        }

        private static bool HayValor(ComboBox combo)
        {
            return combo.SelectedValue != null && combo.SelectedValue != DBNull.Value && !(combo.SelectedValue is DataRowView);
        }

        private void CrearInstituciones(TabPage pagina)
        {
            Panel tarjeta = Tema.Tarjeta("Instituciones", 10, 10, 430, 300);
            pagina.Controls.Add(tarjeta);

            Label explicacion = Tema.Nota("Registre la institución con su dirección detallada: zona, calle, número de puerta " +
                "y tipo de inmueble. Si está en un edificio se piden además el nombre del edificio y el piso.", 402);
            explicacion.Height = 62;
            explicacion.Location = new Point(14, 52);
            tarjeta.Controls.Add(explicacion);

            Button btnRegistrar = Tema.BotonPrincipal("Registrar institución nueva", 402);
            btnRegistrar.Location = new Point(14, 124);
            btnRegistrar.Click += RegistrarInstitucion;
            tarjeta.Controls.Add(btnRegistrar);

            Label seleccion = Tema.Nota("Para corregir o eliminar, primero elija la institución en la lista de la derecha.", 402);
            seleccion.Location = new Point(14, 184);
            tarjeta.Controls.Add(seleccion);

            Button btnModificar = Tema.BotonSecundario("Modificar institución", 196);
            btnModificar.Location = new Point(14, 214);
            btnModificar.Click += ModificarInstitucion;
            tarjeta.Controls.Add(btnModificar);

            Button btnEliminar = Tema.BotonSecundario("Eliminar institución", 196);
            btnEliminar.Location = new Point(220, 214);
            btnEliminar.Click += EliminarInstitucion;
            tarjeta.Controls.Add(btnEliminar);

            Label nota = Tema.Nota("Las instituciones registradas aparecen en Entregas para recibir ayuda.", 430);
            nota.Location = new Point(10, 320);
            pagina.Controls.Add(nota);

            dgvInstituciones = GrillaDerecha(pagina, "Instituciones registradas en " + TextoAlcance());
            Tema.OcultarColumna(dgvInstituciones, "Id Institución");
        }

        private void RegistrarInstitucion(object sender, EventArgs e)
        {
            int idNueva;
            if (Operaciones.Nuevo(this, Catalogo.Instituciones(), null, out idNueva))
            {
                Mensaje.Exito("Institución registrada. Ya puede recibir ayuda desde el módulo Entregas.");
                RecargarInstituciones();
            }
        }

        private void ModificarInstitucion(object sender, EventArgs e)
        {
            object id = Tema.ValorFila(dgvInstituciones, "Id Institución");
            if (id == null)
            {
                Mensaje.Aviso("Primero elija la institución en la lista de la derecha.");
                return;
            }
            if (Operaciones.Modificar(this, Catalogo.Instituciones(), Convert.ToInt32(id), null, null))
            {
                RecargarInstituciones();
            }
        }

        private void EliminarInstitucion(object sender, EventArgs e)
        {
            object id = Tema.ValorFila(dgvInstituciones, "Id Institución");
            if (id == null)
            {
                Mensaje.Aviso("Primero elija la institución en la lista de la derecha.");
                return;
            }
            string resumen = "Institución: " + Tema.ValorFila(dgvInstituciones, "Institución")
                + "\r\nTipo: " + Tema.ValorFila(dgvInstituciones, "Tipo de Institución")
                + "\r\nComunidad: " + Tema.ValorFila(dgvInstituciones, "Comunidad");
            if (Operaciones.Eliminar(this, Catalogo.Instituciones(), Convert.ToInt32(id), resumen))
            {
                RecargarInstituciones();
            }
        }

        private void RecargarInstituciones()
        {
            try
            {
                CargarInstituciones();
            }
            catch (Exception ex)
            {
                Mensaje.Error(ex);
            }
        }

        private void CargarInstituciones()
        {
            dgvInstituciones.DataSource = BaseDatos.Consultar("sp_ListarInstituciones", BaseDatos.Entero("@IdDepartamento", Alcance()));
        }

        private void CrearCampanas(TabPage pagina)
        {
            Panel tarjeta = Tema.Tarjeta("Registrar campaña de donación", 10, 10, 430, 330);
            pagina.Controls.Add(tarjeta);
            int y = 52;

            cboSucursalCampana = Tema.Combo(270);
            cboSucursalCampana.Enabled = Sesion.EsAdministrador;
            cboSucursalCampana.SelectedIndexChanged += delegate
            {
                try
                {
                    CargarCampanas();
                }
                catch (Exception ex)
                {
                    Mensaje.Error(ex);
                }
            };
            Tema.Fila(tarjeta, "Sucursal", cboSucursalCampana, ref y);

            txtCampana = Tema.Caja(270);
            txtCampana.MaxLength = 100;
            txtCampana.PlaceholderText = "Por ejemplo: Campaña de invierno";
            Tema.Fila(tarjeta, "Nombre", txtCampana, ref y);

            cboEmergenciaCampana = Tema.Combo(270);
            Tema.Fila(tarjeta, "Emergencia", cboEmergenciaCampana, ref y);

            dtpInicioCampana = Tema.Fecha(140);
            Tema.Fila(tarjeta, "Empieza el", dtpInicioCampana, ref y);

            chkFinCampana = Tema.Casilla("Tiene fecha de cierre");
            chkFinCampana.Location = new Point(142, y);
            chkFinCampana.CheckedChanged += delegate { dtpFinCampana.Enabled = chkFinCampana.Checked; };
            tarjeta.Controls.Add(chkFinCampana);
            y += 30;

            dtpFinCampana = Tema.Fecha(140);
            dtpFinCampana.Value = DateTime.Today.AddMonths(1);
            dtpFinCampana.Enabled = false;
            Tema.Fila(tarjeta, "Termina el", dtpFinCampana, ref y);

            Button btnGuardar = Tema.BotonPrincipal("Registrar campaña", 270);
            btnGuardar.Location = new Point(142, y + 6);
            btnGuardar.Click += RegistrarCampana;
            tarjeta.Controls.Add(btnGuardar);

            Label nota = Tema.Nota("Las campañas vigentes aparecen en Donaciones para asociar lo recibido.", 430);
            nota.Location = new Point(10, 350);
            pagina.Controls.Add(nota);

            dgvCampanas = GrillaDerecha(pagina, "Campañas vigentes de la sucursal elegida");
            Tema.OcultarColumna(dgvCampanas, "Id Campaña");
        }

        private int SucursalDeCampana()
        {
            if (Sesion.EsAdministrador && HayValor(cboSucursalCampana))
            {
                return Convert.ToInt32(cboSucursalCampana.SelectedValue);
            }
            return Sesion.IdSucursal;
        }

        private void RegistrarCampana(object sender, EventArgs e)
        {
            if (txtCampana.Text.Trim() == "")
            {
                Mensaje.Aviso("Escriba el nombre de la campaña.");
                txtCampana.Focus();
                return;
            }
            if (chkFinCampana.Checked && dtpFinCampana.Value.Date < dtpInicioCampana.Value.Date)
            {
                Mensaje.Aviso("La campaña no puede terminar antes de empezar.");
                return;
            }

            object fechaFin = DBNull.Value;
            if (chkFinCampana.Checked)
            {
                fechaFin = dtpFinCampana.Value.Date;
            }

            try
            {
                BaseDatos.Escalar("sp_RegistrarCampana",
                    BaseDatos.Entero("@IdSucursal", SucursalDeCampana()),
                    BaseDatos.Entero("@IdEmergencia", Tema.ValorCombo(cboEmergenciaCampana)),
                    BaseDatos.Texto("@NombreCampana", 100, txtCampana.Text),
                    BaseDatos.Fecha("@FechaInicio", dtpInicioCampana.Value.Date),
                    BaseDatos.Fecha("@FechaFin", fechaFin),
                    BaseDatos.Entero("@IdUsuario", Sesion.IdUsuario));

                Mensaje.Exito("Campaña registrada. Ya se puede elegir al recibir donaciones.");
                txtCampana.Clear();
                CargarCampanas();
            }
            catch (Exception ex)
            {
                Mensaje.Error(ex);
            }
        }

        private void CargarCampanas()
        {
            if (dgvCampanas == null)
            {
                return;
            }
            dgvCampanas.DataSource = BaseDatos.Consultar("sp_ListarCampanas", BaseDatos.Entero("@IdSucursal", SucursalDeCampana()));
        }

        private void CrearEmergencias(TabPage pagina)
        {
            Label lblTitulo = Tema.Nota("Emergencias activas en " + TextoAlcance() + ". Seleccione la que ya terminó para cerrarla.", 950);
            lblTitulo.Font = Tema.FuenteNegrita;
            lblTitulo.ForeColor = Tema.PrimarioOscuro;
            lblTitulo.Location = new Point(10, 12);
            pagina.Controls.Add(lblTitulo);

            dgvEmergencias = Tema.Grilla();
            dgvEmergencias.Location = new Point(10, 40);
            dgvEmergencias.Size = new Size(950, 380);
            dgvEmergencias.SelectionChanged += delegate { MostrarEmergenciaElegida(); };
            dgvEmergencias.DataBindingComplete += delegate { MostrarEmergenciaElegida(); };
            Tema.OcultarColumna(dgvEmergencias, "Id Emergencia");
            pagina.Controls.Add(dgvEmergencias);

            Panel tarjeta = Tema.Tarjeta("Cerrar emergencia", 10, 432, 950, 114);
            pagina.Controls.Add(tarjeta);

            lblEmergencia = Tema.Nota("Seleccione una emergencia de la lista.", 520);
            lblEmergencia.Font = Tema.FuenteNegrita;
            lblEmergencia.ForeColor = Tema.Texto;
            lblEmergencia.Location = new Point(14, 48);
            tarjeta.Controls.Add(lblEmergencia);

            Label nota = Tema.Nota("Al cerrarla deja de aparecer en Entregas y en las notificaciones.", 520);
            nota.Location = new Point(14, 76);
            tarjeta.Controls.Add(nota);

            Label lblFecha = Tema.Etiqueta("Terminó el");
            lblFecha.Size = new Size(80, 24);
            lblFecha.Location = new Point(548, 62);
            tarjeta.Controls.Add(lblFecha);

            dtpCierre = Tema.Fecha(130);
            dtpCierre.MaxDate = DateTime.Today;
            dtpCierre.Location = new Point(630, 60);
            tarjeta.Controls.Add(dtpCierre);

            Button btnCerrar = Tema.BotonPrincipal("Cerrar emergencia", 160);
            btnCerrar.Location = new Point(776, 54);
            btnCerrar.Click += CerrarEmergencia;
            tarjeta.Controls.Add(btnCerrar);
        }

        private void MostrarEmergenciaElegida()
        {
            object nombre = Tema.ValorFila(dgvEmergencias, "Emergencia");
            if (nombre == null)
            {
                lblEmergencia.Text = "No hay emergencias activas para cerrar.";
                return;
            }
            lblEmergencia.Text = nombre + " · " + Tema.ValorFila(dgvEmergencias, "Municipio") + " · activa hace " +
                                 Tema.ValorFila(dgvEmergencias, "Días Activa") + " día(s)";
        }

        private void CerrarEmergencia(object sender, EventArgs e)
        {
            object id = Tema.ValorFila(dgvEmergencias, "Id Emergencia");
            if (id == null)
            {
                Mensaje.Aviso("Seleccione la emergencia que terminó.");
                return;
            }
            DateTime inicio = Convert.ToDateTime(Tema.ValorFila(dgvEmergencias, "Fecha de Inicio"));
            if (dtpCierre.Value.Date < inicio.Date)
            {
                Mensaje.Aviso("La fecha de cierre no puede ser anterior al inicio de la emergencia (" + inicio.ToString("dd/MM/yyyy") + ").");
                return;
            }
            if (!Mensaje.Confirmar("¿Cerrar la emergencia \"" + Tema.ValorFila(dgvEmergencias, "Emergencia") + "\" con fecha " +
                                   dtpCierre.Value.ToString("dd/MM/yyyy") + "?\n\nYa no se podrán registrar entregas a su nombre."))
            {
                return;
            }

            try
            {
                BaseDatos.Ejecutar("sp_CerrarEmergencia",
                    BaseDatos.Entero("@IdEmergencia", id),
                    BaseDatos.Fecha("@FechaFin", dtpCierre.Value.Date),
                    BaseDatos.Entero("@IdUsuario", Sesion.IdUsuario));

                Mensaje.Exito("Emergencia cerrada.");
                CargarEmergencias();
            }
            catch (Exception ex)
            {
                Mensaje.Error(ex);
            }
        }

        private void CargarEmergencias()
        {
            dgvEmergencias.DataSource = BaseDatos.Consultar("sp_EmergenciasActivas", BaseDatos.Entero("@IdDepartamento", Alcance()));
            MostrarEmergenciaElegida();
            Tema.LlenarCombo(cboEmergenciaCampana,
                BaseDatos.Consultar("sp_EmergenciasActivas", BaseDatos.Entero("@IdDepartamento", Alcance())),
                "Id Emergencia", "Emergencia", "(Campaña regular, sin emergencia)");
        }

        private const string ReglasContrasena =
            "Contraseña temporal: al menos 10 caracteres con mayúscula, minúscula, número y símbolo, o una frase de 15 o más.";

        private static void Seccion(Panel tarjeta, string titulo, int y)
        {
            Label seccion = Tema.Nota(titulo, 402);
            seccion.Font = Tema.FuenteNegrita;
            seccion.ForeColor = Tema.PrimarioOscuro;
            seccion.Location = new Point(14, y);
            tarjeta.Controls.Add(seccion);
        }

        private void CrearUsuarios(TabPage pagina)
        {
            Panel tarjeta = Tema.Tarjeta("Crear usuario", 10, 10, 430, 500);
            pagina.Controls.Add(tarjeta);

            Seccion(tarjeta, "Datos de la persona", 50);
            int y = 78;

            txtNombres = Tema.Caja(270);
            txtNombres.MaxLength = 60;
            txtNombres.PlaceholderText = "Por ejemplo: María Elena";
            Tema.Fila(tarjeta, "Nombres", txtNombres, ref y);

            txtApellidos = Tema.Caja(270);
            txtApellidos.MaxLength = 80;
            txtApellidos.PlaceholderText = "Por ejemplo: Quispe Mamani";
            Tema.Fila(tarjeta, "Apellidos", txtApellidos, ref y);

            cboRol = Tema.Combo(270);
            Tema.Fila(tarjeta, "Rol", cboRol, ref y);

            cboSucursalUsuario = Tema.Combo(270);
            Tema.Fila(tarjeta, "Sucursal", cboSucursalUsuario, ref y);

            Panel separador = new Panel();
            separador.BackColor = Tema.Borde;
            separador.Location = new Point(14, y + 2);
            separador.Size = new Size(402, 1);
            tarjeta.Controls.Add(separador);

            Seccion(tarjeta, "Acceso al sistema", y + 12);
            y += 40;

            txtUsuario = Tema.Caja(270);
            txtUsuario.MaxLength = 30;
            txtUsuario.PlaceholderText = "Mínimo 4 letras, sin espacios";
            txtUsuario.TextChanged += RevisarUsuarioNuevo;
            Tema.Fila(tarjeta, "Usuario", txtUsuario, ref y);

            txtContrasena = Tema.Caja(270);
            txtContrasena.MaxLength = Seguridad.LargoMaximo;
            txtContrasena.UseSystemPasswordChar = true;
            txtContrasena.PlaceholderText = "Contraseña temporal";
            txtContrasena.TextChanged += RevisarUsuarioNuevo;
            Tema.Fila(tarjeta, "Contraseña", txtContrasena, ref y);

            txtRepetir = Tema.Caja(270);
            txtRepetir.MaxLength = Seguridad.LargoMaximo;
            txtRepetir.UseSystemPasswordChar = true;
            txtRepetir.PlaceholderText = "Escríbala otra vez";
            txtRepetir.TextChanged += RevisarUsuarioNuevo;
            Tema.Fila(tarjeta, "Repetir", txtRepetir, ref y);

            chkMostrarClave = Tema.Casilla("Mostrar contraseña");
            chkMostrarClave.Font = Tema.FuentePequena;
            chkMostrarClave.ForeColor = Tema.TextoSuave;
            chkMostrarClave.Location = new Point(142, y - 2);
            chkMostrarClave.CheckedChanged += delegate
            {
                txtContrasena.UseSystemPasswordChar = !chkMostrarClave.Checked;
                txtRepetir.UseSystemPasswordChar = !chkMostrarClave.Checked;
            };
            tarjeta.Controls.Add(chkMostrarClave);
            y += 26;

            lblRevisionUsuario = Tema.Nota(ReglasContrasena, 402);
            lblRevisionUsuario.Height = 54;
            lblRevisionUsuario.Location = new Point(14, y);
            tarjeta.Controls.Add(lblRevisionUsuario);
            y += 58;

            Button btnGuardar = Tema.BotonPrincipal("Crear usuario", 402);
            btnGuardar.Location = new Point(14, y);
            btnGuardar.Click += RegistrarUsuario;
            tarjeta.Controls.Add(btnGuardar);

            Label nota = Tema.Nota("El usuario deberá cambiar esta contraseña la primera vez que ingrese.", 430);
            nota.Location = new Point(10, 518);
            pagina.Controls.Add(nota);

            dgvRoles = GrillaDerecha(pagina, "Qué puede hacer cada rol");
            dgvRoles.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dgvRoles.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            Tema.OcultarColumna(dgvRoles, "Id Rol");
            Tema.OcultarColumna(dgvRoles, "Nivel Jerárquico");
            dgvRoles.DataBindingComplete += delegate
            {
                if (dgvRoles.Columns.Contains("Qué puede hacer"))
                {
                    dgvRoles.Columns["Qué puede hacer"].FillWeight = 320;
                }
            };
        }

        private void RevisarUsuarioNuevo(object sender, EventArgs e)
        {
            string usuario = txtUsuario.Text.Trim();
            string mensaje;
            Color color = Tema.Rojo;
            if (txtContrasena.Text.Length == 0)
            {
                mensaje = ReglasContrasena;
                color = Tema.TextoSuave;
            }
            else
            {
                mensaje = Seguridad.RevisarContrasena(txtContrasena.Text, usuario);
                if (mensaje == null && txtRepetir.Text.Length == 0)
                {
                    mensaje = "La contraseña cumple las reglas. Ahora repítala en el campo de abajo.";
                    color = Tema.Verde;
                }
                else if (mensaje == null && txtRepetir.Text != txtContrasena.Text)
                {
                    mensaje = "Las dos contraseñas todavía no son iguales.";
                    color = Tema.Ambar;
                }
                else if (mensaje == null)
                {
                    mensaje = "La contraseña cumple las reglas y las dos coinciden.";
                    color = Tema.Verde;
                }
            }
            lblRevisionUsuario.Text = mensaje;
            lblRevisionUsuario.ForeColor = color;
        }

        private void RegistrarUsuario(object sender, EventArgs e)
        {
            string usuario = txtUsuario.Text.Trim();
            if (txtNombres.Text.Trim() == "" || txtApellidos.Text.Trim() == "" || !HayValor(cboRol) || !HayValor(cboSucursalUsuario))
            {
                Mensaje.Aviso("Complete nombres, apellidos, rol y sucursal.");
                return;
            }
            if (usuario.Length < 4 || usuario.IndexOf(' ') >= 0)
            {
                Mensaje.Aviso("El nombre de usuario debe tener al menos 4 caracteres y no llevar espacios.");
                txtUsuario.Focus();
                return;
            }
            if (Seguridad.NombreUsuarioProhibido(usuario))
            {
                Mensaje.Aviso("Ese nombre de usuario no está permitido porque es muy fácil de adivinar (por ejemplo admin o root).");
                txtUsuario.Focus();
                return;
            }
            string problema = Seguridad.RevisarContrasena(txtContrasena.Text, usuario);
            if (problema != null)
            {
                Mensaje.Aviso(problema);
                txtContrasena.Focus();
                return;
            }
            if (txtContrasena.Text != txtRepetir.Text)
            {
                Mensaje.Aviso("Las dos contraseñas no son iguales. Escríbalas de nuevo.");
                txtRepetir.Clear();
                txtRepetir.Focus();
                return;
            }
            if (!Mensaje.Confirmar("¿Crear el usuario \"" + usuario + "\" con rol " + cboRol.Text + " en " + cboSucursalUsuario.Text + "?"))
            {
                return;
            }

            byte[] sal = Seguridad.NuevaSal();
            byte[] hash = Seguridad.CalcularHash(txtContrasena.Text, sal, Seguridad.IteracionesPorDefecto);
            try
            {
                BaseDatos.Escalar("sp_RegistrarUsuario",
                    BaseDatos.Entero("@IdUsuarioAdmin", Sesion.IdUsuario),
                    BaseDatos.Entero("@IdRol", cboRol.SelectedValue),
                    BaseDatos.Entero("@IdSucursal", cboSucursalUsuario.SelectedValue),
                    BaseDatos.Texto("@NombreUsuario", 30, usuario),
                    BaseDatos.Texto("@Nombres", 60, txtNombres.Text),
                    BaseDatos.Texto("@Apellidos", 80, txtApellidos.Text),
                    BaseDatos.Binario("@ContrasenaSal", Seguridad.LargoSal, sal),
                    BaseDatos.Binario("@ContrasenaHash", Seguridad.LargoHash, hash),
                    BaseDatos.Entero("@Iteraciones", Seguridad.IteracionesPorDefecto));

                Mensaje.Exito("Usuario \"" + usuario + "\" creado. Al ingresar por primera vez deberá cambiar la contraseña temporal.");
                txtNombres.Clear();
                txtApellidos.Clear();
                txtUsuario.Clear();
                txtContrasena.Clear();
                txtRepetir.Clear();
                chkMostrarClave.Checked = false;
            }
            catch (Exception ex)
            {
                Mensaje.Error(ex);
            }
            finally
            {
                Seguridad.Borrar(hash);
            }
        }

        private void CargarTodo()
        {
            try
            {
                CargarInstituciones();

                DataTable sucursales = BaseDatos.Consultar("sp_ListarSucursales");
                sucursales.Columns.Add("Orden", typeof(int), "IIF([Id Sucursal] = " + Sesion.IdSucursal + ", 0, 1)");
                sucursales.DefaultView.Sort = "Orden, Sucursal";
                if (!Sesion.EsAdministrador)
                {
                    sucursales.DefaultView.RowFilter = "[Id Sucursal] = " + Sesion.IdSucursal;
                }
                Tema.LlenarCombo(cboSucursalCampana, sucursales, "Id Sucursal", "Sucursal", null);
                CargarCampanas();
                CargarEmergencias();

                if (Sesion.EsAdministrador)
                {
                    DataTable roles = BaseDatos.Consultar("sp_ListarRoles");
                    dgvRoles.DataSource = roles;
                    Tema.LlenarCombo(cboRol, roles.Copy(), "Id Rol", "Rol", null);
                    Tema.LlenarCombo(cboSucursalUsuario, BaseDatos.Consultar("sp_ListarSucursales"), "Id Sucursal", "Sucursal", null);
                    cboRol.SelectedIndex = cboRol.Items.Count - 1;
                }
            }
            catch (Exception ex)
            {
                Mensaje.Error(ex);
            }
        }
    }
}
