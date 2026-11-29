using System;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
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

        public FormPrincipal()
        {
            SuspendLayout();
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            Text = "Manos Solidarias - Pastoral Social Cáritas Bolivia";
            Size = new Size(1280, 780);
            MinimumSize = new Size(1000, 640);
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

            // Las notificaciones se vuelven a contar solas cada 2 minutos.
            temporizador = new Timer();
            temporizador.Interval = 120000;
            temporizador.Tick += delegate { CargarNotificaciones(true); };

            Load += delegate
            {
                AbrirModulo("Inicio");
                CargarNotificaciones(false);
                temporizador.Start();
                if (notificaciones != null && notificaciones.Rows.Count > 0)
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

            // Botón de alertas: rojo y con parpadeo cuando hay algo urgente (ver Estilos/BotonAlerta.cs).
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

            // Círculo con las iniciales del usuario.
            string iniciales = Iniciales(Sesion.NombreCompleto);
            Panel avatar = new Panel();
            avatar.Size = new Size(40, 40);
            avatar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            avatar.Location = new Point(panelEncabezado.Width - 62, 11);
            avatar.Paint += delegate (object sender, PaintEventArgs e)
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (SolidBrush brocha = new SolidBrush(Tema.Rojo))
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
            // Fondo rojo con degradado de arriba hacia abajo. Las opciones del menú continúan el mismo degradado.
            panelMenu.Paint += delegate (object sender, PaintEventArgs e)
            {
                PintarFondoMenu(e.Graphics, 0, panelMenu.Width, panelMenu.Height);
            };
            panelMenu.Resize += delegate { panelMenu.Invalidate(true); };
            Controls.Add(panelMenu);

            // Logotipo: cuadro blanco con la cruz roja y el nombre del sistema, dibujados.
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
                using (SolidBrush rojo = new SolidBrush(Tema.Rojo))
                {
                    g.FillRectangle(rojo, 38, 34, 6, 22);
                    g.FillRectangle(rojo, 30, 42, 22, 6);
                }
                TextRenderer.DrawText(g, "Manos Solidarias", Tema.FuenteSubtitulo, new Point(70, 24), Color.White);
                TextRenderer.DrawText(g, "Pastoral Social Cáritas", Tema.FuentePequena, new Point(71, 46), Tema.MenuTextoSuave);
            };
            panelMenu.Controls.Add(logo);

            Label seccion = new Label();
            seccion.Text = "MÓDULOS";
            seccion.Font = new Font("Segoe UI Semibold", 8F);
            seccion.ForeColor = Color.FromArgb(255, 196, 204);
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
            separador.BackColor = Color.FromArgb(196, 60, 84);
            separador.Dock = DockStyle.Bottom;
            separador.Height = 1;
            panelMenu.Controls.Add(separador);

            OpcionMenu btnSalir = new OpcionMenu();
            btnSalir.Text = "Cerrar sesión";
            btnSalir.Icono = "\uE7E8";
            btnSalir.Dock = DockStyle.Bottom;
            btnSalir.Height = 48;
            btnSalir.Click += CerrarSesion;
            panelMenu.Controls.Add(btnSalir);
        }

        // Pinta el tramo del degradado del menú que corresponde a un control ubicado a la altura "arriba".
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
            boton.Click += delegate { AbrirModulo(texto); };
            panelMenu.Controls.Add(boton);
            y += 44;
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

        // Abre un módulo por su nombre (el mismo texto del menú y de la columna Módulo de las notificaciones).
        private void AbrirModulo(string modulo)
        {
            AbrirModulo(modulo, null);
        }

        // tarea: si se indica, el módulo se abre directamente en esa tarea (pestaña, filtro o fila).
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

        // Los módulos están diseñados a 1020 x 680. En pantallas anchas se centran en el espacio libre
        // (antes quedaban pegados a la izquierda); en ventanas pequeñas aparece la barra de desplazamiento.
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

        // silencioso = true: si falla (por ejemplo, se cortó la red) no interrumpe al usuario con un mensaje.
        private void CargarNotificaciones(bool silencioso)
        {
            try
            {
                notificaciones = FormNotificaciones.Cargar();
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
                if (!silencioso)
                {
                    Mensaje.Error(ex);
                }
            }
        }

        private void MostrarNotificaciones(object sender, EventArgs e)
        {
            if (sender != null)
            {
                CargarNotificaciones(false);
            }
            if (notificaciones == null)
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
                // Abre el módulo y lo deja directamente en la tarea de la notificación.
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
                CerroSesion = true;
                Sesion.Cerrar();
                Close();
            }
        }
    }
}
