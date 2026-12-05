using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ManosSolidarias
{
    public class FormPrincipal : Form
    {
        public bool CerroSesion;

        private Panel panelMenu;
        private Panel panelEncabezado;
        private Panel panelContenido;
        private BotonAlerta btnNotificaciones;
        private Task cargaNotificaciones;
        private bool mostrandoNotificaciones;
        private Form formularioActual;
        private OpcionMenu botonActivo;

        private OpcionMenu btnInicio;
        private OpcionMenu btnFamilias;
        private OpcionMenu btnDonaciones;
        private OpcionMenu btnEntregas;
        private OpcionMenu btnInventario;
        private OpcionMenu btnTransferencias;
        private OpcionMenu btnReportes;
        private OpcionMenu btnHistorial;
        private OpcionMenu btnAdministracion;
        private OpcionMenu btnMantenimiento;

        private DataTable notificaciones;
        private Timer temporizador;

        private Timer temporizadorInactividad;

        public FormPrincipal()
        {
            SuspendLayout();
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            Text = "Manos Solidarias - Pastoral Social Cáritas Bolivia";
            Size = new Size(1280, 780);
            MinimumSize = new Size(1000, 720);
            StartPosition = FormStartPosition.CenterScreen;
            WindowState = FormWindowState.Maximized;
            BackColor = Tema.Crema;
            Font = Tema.Fuente;

            panelContenido = new Panel();
            panelContenido.Dock = DockStyle.Fill;
            panelContenido.BackColor = Tema.Crema;
            panelContenido.AutoScroll = true;
            panelContenido.Resize += delegate { CentrarFormulario(); };
            Controls.Add(panelContenido);

            CrearEncabezado();
            CrearMenu();

            temporizador = new Timer();
            temporizador.Interval = 120000;
            temporizador.Tick += async delegate { await CargarNotificaciones(true); };

            temporizadorInactividad = new Timer();
            temporizadorInactividad.Interval = 15000;
            temporizadorInactividad.Tick += RevisarInactividad;

            Load += async delegate
            {
                AbrirModulo("Inicio");
                temporizador.Start();
                Inactividad.Instalar();
                temporizadorInactividad.Start();
                await CargarNotificaciones(false);
                if (!IsDisposed && !CerroSesion && notificaciones != null && notificaciones.Rows.Count > 0)
                {
                    MostrarNotificaciones(null, null);
                }
            };

            FormClosing += delegate (object sender, FormClosingEventArgs e)
            {
                if (!CerroSesion && e.CloseReason == CloseReason.UserClosing && !PuedeSalirDelModulo())
                {
                    e.Cancel = true;
                }
            };

            FormClosed += delegate
            {
                temporizador.Stop();
                temporizador.Dispose();
                temporizadorInactividad.Stop();
                temporizadorInactividad.Dispose();
                if (!CerroSesion && Sesion.IdUsuario > 0)
                {
                    RegistrarSalida("Cerró el programa");
                }
            };

            ResumeLayout(false);
            PerformLayout();
        }

        private void CrearEncabezado()
        {
            panelEncabezado = new Panel();
            panelEncabezado.Dock = DockStyle.Top;
            panelEncabezado.Height = 64;
            panelEncabezado.BackColor = Color.White;
            Controls.Add(panelEncabezado);

            btnNotificaciones = new BotonAlerta();
            btnNotificaciones.Location = new Point(20, 12);
            btnNotificaciones.Click += MostrarNotificaciones;
            panelEncabezado.Controls.Add(btnNotificaciones);

            Label lblFecha = new Label();
            lblFecha.Text = DateTime.Now.ToString("dddd, d 'de' MMMM 'de' yyyy");
            lblFecha.Font = Tema.Fuente;
            lblFecha.ForeColor = Tema.TextoSuave;
            lblFecha.AutoSize = true;
            lblFecha.Location = new Point(286, 21);
            panelEncabezado.Controls.Add(lblFecha);

            Label lblUsuario = new Label();
            lblUsuario.Text = Sesion.NombreCompleto;
            lblUsuario.Font = Tema.FuenteNegrita;
            lblUsuario.ForeColor = Tema.Texto;
            lblUsuario.TextAlign = ContentAlignment.MiddleRight;
            lblUsuario.Size = new Size(480, 22);
            lblUsuario.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblUsuario.Location = new Point(panelEncabezado.Width - 554, 10);
            panelEncabezado.Controls.Add(lblUsuario);

            Label lblSucursal = new Label();
            lblSucursal.Text = Sesion.Rol + "  ·  " + Sesion.Sucursal;
            lblSucursal.Font = Tema.FuentePequena;
            lblSucursal.ForeColor = Tema.TextoSuave;
            lblSucursal.TextAlign = ContentAlignment.MiddleRight;
            lblSucursal.Size = new Size(480, 20);
            lblSucursal.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblSucursal.Location = new Point(panelEncabezado.Width - 554, 34);
            panelEncabezado.Controls.Add(lblSucursal);

            string iniciales = Iniciales(Sesion.NombreCompleto);
            Panel avatar = new Panel();
            avatar.Size = new Size(40, 40);
            avatar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            avatar.Location = new Point(panelEncabezado.Width - 62, 11);
            avatar.Paint += delegate (object sender, PaintEventArgs e)
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (SolidBrush brocha = new SolidBrush(Tema.Primario))
                {
                    e.Graphics.FillEllipse(brocha, 0, 0, 39, 39);
                }
                TextRenderer.DrawText(e.Graphics, iniciales, Tema.FuenteNegrita, new Rectangle(0, 0, 40, 40), Color.White,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);
            };
            panelEncabezado.Controls.Add(avatar);

            Panel linea = new Panel();
            linea.Dock = DockStyle.Bottom;
            linea.Height = 1;
            linea.BackColor = Tema.Borde;
            panelEncabezado.Controls.Add(linea);
            EventHandler ajustar = delegate {
                int ancho = panelEncabezado.ClientSize.Width;
                int disponible = Math.Max(100, Math.Min(380, ancho - 320));
                lblUsuario.SetBounds(ancho - 74 - disponible, 10, disponible, 22);
                lblSucursal.SetBounds(ancho - 74 - disponible, 34, disponible, 20);
                avatar.Location = new Point(ancho - 62, 11);
                lblFecha.Visible = ancho >= 990;
            };
            lblUsuario.AutoEllipsis = true; lblSucursal.AutoEllipsis = true;
            panelEncabezado.Resize += ajustar;
            ajustar(panelEncabezado, EventArgs.Empty);
        }

        private static string Iniciales(string nombre)
        {
            string resultado = "";
            if (nombre != null)
            {
                foreach (string parte in nombre.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries))
                {
                    if (resultado.Length < 2)
                    {
                        resultado += char.ToUpper(parte[0]);
                    }
                }
            }
            return resultado;
        }

        private void CrearMenu()
        {
            panelMenu = new Panel();
            panelMenu.Dock = DockStyle.Left;
            panelMenu.Width = 230;
            panelMenu.BackColor = Tema.Menu;
            panelMenu.Paint += delegate (object sender, PaintEventArgs e)
            {
                PintarFondoMenu(e.Graphics, 0, panelMenu.Width, panelMenu.Height);
            };
            panelMenu.Resize += delegate { panelMenu.Invalidate(true); };
            Controls.Add(panelMenu);

            Panel logo = new Panel();
            logo.Location = new Point(0, 0);
            logo.Size = new Size(230, 92);
            logo.Paint += delegate (object sender, PaintEventArgs e)
            {
                Graphics g = e.Graphics;
                PintarFondoMenu(g, logo.Top, logo.Width, logo.Height);
                g.SmoothingMode = SmoothingMode.AntiAlias;
                using (GraphicsPath ruta = Tema.RutaRedondeada(new Rectangle(20, 24, 42, 42), 11))
                using (SolidBrush blanco = new SolidBrush(Color.White))
                {
                    g.FillPath(blanco, ruta);
                }
                g.SmoothingMode = SmoothingMode.None;
                using (SolidBrush rojo = new SolidBrush(Tema.Primario))
                {
                    IdentidadVisual.Corazon(g, new Rectangle(27, 31, 28, 28), Tema.Primario);
                }
                TextRenderer.DrawText(g, "Manos Solidarias", Tema.FuenteSubtitulo, new Point(70, 24), Color.White);
                TextRenderer.DrawText(g, "Pastoral Social Cáritas", Tema.FuentePequena, new Point(71, 46), Tema.MenuTextoSuave);
            };
            panelMenu.Controls.Add(logo);

            Label seccion = new Label();
            seccion.Text = "ESPACIO DE TRABAJO";
            seccion.Font = new Font("Segoe UI Semibold", 8F);
            seccion.ForeColor = Tema.Salvia;
            seccion.BackColor = Color.Transparent;
            seccion.AutoSize = true;
            seccion.Location = new Point(24, 98);
            panelMenu.Controls.Add(seccion);

            int y = 122;
            btnInicio = BotonMenu("Inicio", "\uE80F", ref y);
            btnFamilias = BotonMenu("Familias", "\uE716", ref y);
            btnDonaciones = BotonMenu("Donaciones", "\uEB51", ref y);
            btnEntregas = BotonMenu("Entregas", "\uE724", ref y);
            btnInventario = BotonMenu("Inventario", "\uE7B8", ref y);
            btnTransferencias = BotonMenu("Transferencias", "\uE8AB", ref y);
            if (Sesion.EsSupervisorOSuperior)
            {
                btnReportes = BotonMenu("Reportes", "\uE9D2", ref y);
                btnAdministracion = BotonMenu("Administración", "\uE713", ref y);
            }
            btnMantenimiento = BotonMenu("Mantenimiento", "\uE90F", ref y);
            btnHistorial = BotonMenu("Historial", "\uE81C", ref y);

            Panel separador = new Panel();
            separador.BackColor = Tema.MenuEncima;
            separador.Dock = DockStyle.Bottom;
            separador.Height = 1;
            panelMenu.Controls.Add(separador);

            OpcionMenu btnMiContrasena = new OpcionMenu();
            btnMiContrasena.Text = "Mi contraseña";
            btnMiContrasena.Icono = "\uE8D7";
            btnMiContrasena.Dock = DockStyle.Bottom;
            btnMiContrasena.Height = 44;
            btnMiContrasena.Click += delegate
            {
                using (FormCambiarContrasena cambio = new FormCambiarContrasena(false, null))
                {
                    cambio.ShowDialog(this);
                }
            };
            panelMenu.Controls.Add(btnMiContrasena);

            OpcionMenu btnSalir = new OpcionMenu();
            btnSalir.Text = "Cerrar sesión";
            btnSalir.Icono = "\uE7E8";
            btnSalir.Dock = DockStyle.Bottom;
            btnSalir.Height = 48;
            btnSalir.Click += CerrarSesion;
            panelMenu.Controls.Add(btnSalir);
        }

        private void PintarFondoMenu(Graphics g, int arriba, int ancho, int alto)
        {
            if (panelMenu.Height <= 0 || ancho <= 0 || alto <= 0)
            {
                return;
            }
            using (LinearGradientBrush fondo = new LinearGradientBrush(new Rectangle(0, -arriba - 1, ancho, panelMenu.Height + 2),
                Tema.MenuArriba, Tema.MenuAbajo, 90F))
            {
                g.FillRectangle(fondo, 0, 0, ancho, alto);
            }
        }

        private OpcionMenu BotonMenu(string texto, string icono, ref int y)
        {
            OpcionMenu boton = new OpcionMenu();
            boton.Text = texto;
            boton.Icono = icono;
            boton.Location = new Point(0, y);
            boton.Height = 40;
            boton.Click += delegate { AbrirModulo(texto); };
            panelMenu.Controls.Add(boton);
            y += 40;
            return boton;
        }

        private bool PuedeSalirDelModulo()
        {
            FormBase actual = formularioActual as FormBase;
            if (actual == null || !actual.TieneCambiosPendientes)
            {
                return true;
            }
            return Mensaje.Confirmar("Tiene una lista armada que todavía no registró. Si sale de este módulo se perderá.\n\n¿Desea salir de todos modos?");
        }

        private void AbrirModulo(string modulo)
        {
            AbrirModulo(modulo, null);
        }

        private void AbrirModulo(string modulo, string tarea)
        {
            OpcionMenu boton = BotonDeModulo(modulo);
            if (boton == null || !PuedeSalirDelModulo())
            {
                return;
            }

            Form formulario;
            try
            {
                formulario = CrearModulo(modulo);
            }
            catch (Exception ex)
            {
                Mensaje.Error(ex);
                return;
            }
            AbrirFormulario(formulario, boton);

            FormBase abierto = formulario as FormBase;
            if (tarea != null && abierto != null)
            {
                try
                {
                    abierto.IrATarea(tarea);
                }
                catch (Exception ex)
                {
                    Mensaje.Error(ex);
                }
            }
        }

        private OpcionMenu BotonDeModulo(string modulo)
        {
            switch (modulo)
            {
                case "Inicio": return btnInicio;
                case "Familias": return btnFamilias;
                case "Donaciones": return btnDonaciones;
                case "Entregas": return btnEntregas;
                case "Inventario": return btnInventario;
                case "Transferencias": return btnTransferencias;
                case "Reportes": return btnReportes;
                case "Administración": return btnAdministracion;
                case "Mantenimiento": return btnMantenimiento;
                case "Historial": return btnHistorial;
                default: return null;
            }
        }

        private Form CrearModulo(string modulo)
        {
            switch (modulo)
            {
                case "Familias": return new FormFamilias();
                case "Donaciones": return new FormDonaciones();
                case "Entregas": return new FormEntregas();
                case "Inventario": return new FormInventario();
                case "Transferencias": return new FormTransferencias();
                case "Reportes": return new FormReportes();
                case "Administración": return new FormAdministracion();
                case "Mantenimiento": return new FormMantenimiento();
                case "Historial": return new FormHistorial();
                default: return new FormInicio(AbrirModulo);
            }
        }

        private void AbrirFormulario(Form formulario, OpcionMenu boton)
        {
            panelContenido.SuspendLayout();
            if (formularioActual != null)
            {
                panelContenido.Controls.Remove(formularioActual);
                formularioActual.Close();
                formularioActual.Dispose();
            }

            formularioActual = formulario;
            formulario.TopLevel = false;
            formulario.FormBorderStyle = FormBorderStyle.None;
            panelContenido.AutoScrollPosition = new Point(0, 0);
            panelContenido.Controls.Add(formulario);
            formulario.Show();
            CentrarFormulario();
            panelContenido.ResumeLayout();

            if (botonActivo != null)
            {
                botonActivo.Activa = false;
            }
            boton.Activa = true;
            botonActivo = boton;
        }

        private void CentrarFormulario()
        {
            if (formularioActual == null || formularioActual.IsDisposed)
            {
                return;
            }
            int ancho = 1020 * DeviceDpi / 96;
            int alto = 680 * DeviceDpi / 96;
            int x = Math.Max(0, (panelContenido.ClientSize.Width - ancho) / 2);
            formularioActual.SetBounds(x + panelContenido.AutoScrollPosition.X, panelContenido.AutoScrollPosition.Y, ancho, alto);
        }

        private Task CargarNotificaciones(bool silencioso)
        {
            if (cargaNotificaciones == null || cargaNotificaciones.IsCompleted)
            {
                cargaNotificaciones = CargarNotificacionesEnSegundoPlano(silencioso);
            }
            return cargaNotificaciones;
        }

        private async Task CargarNotificacionesEnSegundoPlano(bool silencioso)
        {
            try
            {
                DataTable cargadas = await Task.Run(() => FormNotificaciones.Cargar());
                if (IsDisposed || CerroSesion)
                {
                    return;
                }
                notificaciones = cargadas;
                int total = notificaciones.Rows.Count;
                bool hayUrgentes = false;
                foreach (DataRow fila in notificaciones.Rows)
                {
                    if (fila["Importancia"].ToString() == "Alta")
                    {
                        hayUrgentes = true;
                    }
                }
                btnNotificaciones.Mostrar(total, hayUrgentes);
            }
            catch (Exception ex)
            {
                if (!silencioso && !IsDisposed)
                {
                    Mensaje.Error(ex);
                }
            }
        }

        private async void MostrarNotificaciones(object sender, EventArgs e)
        {
            if (mostrandoNotificaciones)
            {
                return;
            }
            mostrandoNotificaciones = true;
            try
            {
                await AbrirVentanaNotificaciones(sender != null);
            }
            finally
            {
                mostrandoNotificaciones = false;
            }
        }

        private async Task AbrirVentanaNotificaciones(bool recargar)
        {
            if (recargar)
            {
                await CargarNotificaciones(false);
            }
            if (notificaciones == null || IsDisposed || CerroSesion)
            {
                return;
            }

            string moduloElegido = null;
            string tareaElegida = null;
            using (FormNotificaciones ventana = new FormNotificaciones(notificaciones))
            {
                if (ventana.ShowDialog(this) == DialogResult.OK)
                {
                    moduloElegido = ventana.ModuloElegido;
                    tareaElegida = ventana.TareaElegida;
                }
            }
            if (moduloElegido != null)
            {
                AbrirModulo(moduloElegido, tareaElegida);
            }
        }

        private void CerrarSesion(object sender, EventArgs e)
        {
            FormBase actual = formularioActual as FormBase;
            bool confirmado;
            if (actual != null && actual.TieneCambiosPendientes)
            {
                confirmado = Mensaje.Confirmar("Tiene una lista armada que todavía no registró y se perderá.\n\n¿Desea cerrar sesión de todos modos?");
            }
            else
            {
                confirmado = Mensaje.Confirmar("¿Desea cerrar sesión?");
            }

            if (confirmado)
            {
                RegistrarSalida("Cerró sesión");
                CerroSesion = true;
                Sesion.Cerrar();
                Close();
            }
        }

        private void RevisarInactividad(object sender, EventArgs e)
        {
            if (CerroSesion || Inactividad.MinutosSinActividad < Sesion.MinutosInactividad)
            {
                return;
            }
            temporizadorInactividad.Stop();
            temporizador.Stop();

            string minutos = Sesion.MinutosInactividad == 1 ? "1 minuto" : Sesion.MinutosInactividad + " minutos";
            RegistrarSalida("Sesión cerrada por " + minutos + " de inactividad");
            Sesion.MotivoCierre = "Su sesión se cerró porque pasaron " + minutos + " sin actividad. Vuelva a ingresar.";
            CerroSesion = true;
            Sesion.Cerrar();

            List<Form> abiertas = new List<Form>();
            foreach (Form ventana in Application.OpenForms)
            {
                abiertas.Add(ventana);
            }
            foreach (Form ventana in abiertas)
            {
                if (ventana != this && ventana.TopLevel && !ventana.IsDisposed)
                {
                    ventana.Close();
                }
            }
            BeginInvoke(new MethodInvoker(Close));
        }

        private static void RegistrarSalida(string motivo)
        {
            if (Sesion.IdUsuario <= 0)
            {
                return;
            }
            try
            {
                BaseDatos.Ejecutar("sp_CerrarSesion",
                    BaseDatos.Entero("@IdUsuario", Sesion.IdUsuario),
                    BaseDatos.Texto("@Motivo", 100, motivo));
            }
            catch (Exception)
            {
            }
        }
    }
}
