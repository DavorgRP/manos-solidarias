using System;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Windows.Forms;

namespace ManosSolidarias
{
    public class FormLogin : Form
    {
        private TextBox txtUsuario;
        private TextBox txtContrasena;
        private Button btnIngresar;

        private Label lblMayusculas;
        private Label lblEstado;
        private Timer temporizadorEspera;
        private int intentosFallidos;
        private int segundosEspera;

        public FormLogin()
        {
            SuspendLayout();
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            Text = "Manos Solidarias - Iniciar sesión";
            ClientSize = new Size(860, 520);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            BackColor = Color.White;
            Font = Tema.Fuente;

            Panel presentacion = new Panel();
            presentacion.Location = new Point(0, 0);
            presentacion.Size = new Size(400, 520);
            presentacion.Paint += PintarPresentacion;
            Controls.Add(presentacion);

            Label titulo = new Label();
            titulo.Text = "Bienvenido de nuevo";
            titulo.Font = new Font("Segoe UI Semibold", 22F);
            titulo.ForeColor = Tema.Texto;
            titulo.AutoSize = true;
            titulo.Location = new Point(456, 88);
            Controls.Add(titulo);
            Label acceso = Tema.Nota("ACCESO AL SISTEMA", 340);
            acceso.Font = new Font("Segoe UI Semibold", 9F);
            acceso.ForeColor = Tema.Primario;
            acceso.Location = new Point(460, 58);
            Controls.Add(acceso);

            Label subtitulo = Tema.Nota("Ingrese con el usuario que le dio el administrador.", 340);
            subtitulo.Font = Tema.Fuente;
            subtitulo.Location = new Point(460, 142);
            Controls.Add(subtitulo);

            Label lblUsuario = Tema.Etiqueta("Usuario");
            lblUsuario.Font = Tema.FuenteNegrita;
            lblUsuario.Location = new Point(460, 190);
            Controls.Add(lblUsuario);

            txtUsuario = Tema.Caja(316);
            txtUsuario.MaxLength = 30;
            txtUsuario.PlaceholderText = "Su nombre de usuario";
            Panel marcoUsuario = Tema.CajaRedondeada(txtUsuario, 340);
            marcoUsuario.Location = new Point(460, 216);
            Controls.Add(marcoUsuario);

            Label lblContrasena = Tema.Etiqueta("Contraseña");
            lblContrasena.Font = Tema.FuenteNegrita;
            lblContrasena.Location = new Point(460, 272);
            Controls.Add(lblContrasena);

            txtContrasena = Tema.Caja(316);
            txtContrasena.MaxLength = Seguridad.LargoMaximo;
            txtContrasena.PlaceholderText = "Su contraseña";
            txtContrasena.UseSystemPasswordChar = true;
            Panel marcoContrasena = Tema.CajaRedondeada(txtContrasena, 340);
            marcoContrasena.Location = new Point(460, 298);
            Controls.Add(marcoContrasena);

            CheckBox chkMostrar = Tema.Casilla("Mostrar contraseña");
            chkMostrar.Font = Tema.FuentePequena;
            chkMostrar.ForeColor = Tema.TextoSuave;
            chkMostrar.Location = new Point(462, 348);
            chkMostrar.CheckedChanged += delegate { txtContrasena.UseSystemPasswordChar = !chkMostrar.Checked; };
            Controls.Add(chkMostrar);

            lblMayusculas = Tema.Nota("⚠ Bloq Mayús está activado", 180);
            lblMayusculas.ForeColor = Tema.Rojo;
            lblMayusculas.TextAlign = ContentAlignment.MiddleRight;
            lblMayusculas.Location = new Point(620, 348);
            lblMayusculas.Visible = false;
            Controls.Add(lblMayusculas);
            txtContrasena.KeyUp += delegate { RevisarMayusculas(); };
            txtContrasena.Enter += delegate { RevisarMayusculas(); };
            Activated += delegate { RevisarMayusculas(); };

            btnIngresar = Tema.BotonPrincipal("Iniciar sesión  →", 340);
            btnIngresar.Height = 44;
            btnIngresar.Location = new Point(460, 392);
            btnIngresar.Click += Ingresar;
            Controls.Add(btnIngresar);

            lblEstado = Tema.Nota("", 340);
            lblEstado.Height = 34;
            lblEstado.ForeColor = Tema.Rojo;
            lblEstado.TextAlign = ContentAlignment.MiddleCenter;
            lblEstado.Location = new Point(460, 438);
            Controls.Add(lblEstado);

            temporizadorEspera = new Timer();
            temporizadorEspera.Interval = 1000;
            temporizadorEspera.Tick += ContarEspera;
            FormClosed += delegate
            {
                temporizadorEspera.Stop();
                temporizadorEspera.Dispose();
            };

            Shown += delegate
            {
                if (Sesion.MotivoCierre != null)
                {
                    lblEstado.Text = Sesion.MotivoCierre;
                    Sesion.MotivoCierre = null;
                }
            };

            Label pie = Tema.Nota("Sistema de gestión de ayuda humanitaria", 340);
            pie.TextAlign = ContentAlignment.MiddleCenter;
            pie.Location = new Point(460, 474);
            Controls.Add(pie);

            AcceptButton = btnIngresar;

            ResumeLayout(false);
            PerformLayout();
        }

        private void PintarPresentacion(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Rectangle zona = ((Control)sender).ClientRectangle;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;

            using (LinearGradientBrush degradado = new LinearGradientBrush(zona, Tema.Primario, Tema.Vino, 60F))
            {
                g.FillRectangle(degradado, zona);
            }

            using (SolidBrush velo = new SolidBrush(Color.FromArgb(20, 255, 255, 255)))
            {
                g.FillEllipse(velo, 230, -90, 300, 300);
                g.FillEllipse(velo, -120, 360, 280, 280);
                g.FillEllipse(velo, 250, 400, 120, 120);
                IdentidadVisual.Corazon(g, new Rectangle(263, 44, 83, 83), Tema.Dorado);
            }

            using (GraphicsPath cuadro = Tema.RutaRedondeada(new Rectangle(48, 150, 64, 64), 16))
            using (SolidBrush blanco = new SolidBrush(Color.White))
            using (SolidBrush rojo = new SolidBrush(Tema.Primario))
            {
                g.FillPath(blanco, cuadro);
                IdentidadVisual.Corazon(g, new Rectangle(60, 162, 40, 40), Tema.Primario);
            }

            using (Font fuenteNombre = new Font("Segoe UI Semibold", 25F))
            using (Font fuenteLema = new Font("Segoe UI", 11.5F))
            using (SolidBrush blanco = new SolidBrush(Color.White))
            using (SolidBrush suave = new SolidBrush(Color.FromArgb(225, 255, 255, 255)))
            {
                g.DrawString("Manos Solidarias", fuenteNombre, blanco, 42, 232);
                g.DrawString("Cada ayuda cuenta.", fuenteLema, blanco, 48, 330);
                g.DrawString("Cada familia importa.", fuenteLema, blanco, 48, 355);
                g.DrawString("Pastoral Social Cáritas Bolivia", fuenteLema, suave, 48, 284);
                g.DrawString("Juntos llevamos ayuda a quien más lo necesita", Tema.FuentePequena, suave, 48, 462);
            }
        }

        private void RevisarMayusculas()
        {
            lblMayusculas.Visible = Control.IsKeyLocked(Keys.CapsLock);
        }

        private void Ingresar(object sender, EventArgs e)
        {
            string usuario = txtUsuario.Text.Trim();
            string clave = txtContrasena.Text;
            if (usuario == "" || clave == "")
            {
                Mensaje.Aviso("Escriba su usuario y su contraseña.");
                return;
            }
            if (segundosEspera > 0)
            {
                return;
            }

            btnIngresar.Enabled = false;
            Cursor = Cursors.WaitCursor;
            byte[] hash = null;
            try
            {
                hash = Seguridad.HashDeUsuario(usuario, clave);
                DataTable tabla = BaseDatos.Consultar("sp_IniciarSesion",
                    BaseDatos.Texto("@NombreUsuario", 30, usuario),
                    BaseDatos.Binario("@ContrasenaHash", Seguridad.LargoHash, hash));

                if (tabla.Rows.Count == 0)
                {
                    txtContrasena.Clear();
                    intentosFallidos++;
                    Cursor = Cursors.Default;
                    Mensaje.Aviso("No se pudo iniciar sesión: el usuario o la contraseña no son correctos, " +
                        "o la cuenta está bloqueada o desactivada.\n\nPor seguridad, después de 5 intentos fallidos " +
                        "la cuenta se bloquea 15 minutos. Si olvidó su contraseña, pida al Administrador una temporal.");
                    EmpezarEspera();
                    txtContrasena.Focus();
                    return;
                }

                DataRow fila = tabla.Rows[0];
                Sesion.IdUsuario = Convert.ToInt32(fila["Id Usuario"]);
                Sesion.NombreUsuario = fila["Usuario"].ToString();
                Sesion.NombreCompleto = fila["Nombre Completo"].ToString();
                Sesion.Rol = fila["Rol"].ToString();
                Sesion.Nivel = Convert.ToInt32(fila["Nivel"]);
                Sesion.IdSucursal = Convert.ToInt32(fila["Id Sucursal"]);
                Sesion.Sucursal = fila["Sucursal"].ToString();
                Sesion.IdDepartamento = Convert.ToInt32(fila["Id Departamento"]);
                Sesion.Departamento = fila["Departamento"].ToString();
                Sesion.MinutosInactividad = Convert.ToInt32(fila["Minutos de Inactividad"]);
                Cursor = Cursors.Default;

                if (Convert.ToBoolean(fila["Debe Cambiar Contraseña"]))
                {
                    using (FormCambiarContrasena cambio = new FormCambiarContrasena(true, clave))
                    {
                        if (cambio.ShowDialog(this) != DialogResult.OK)
                        {
                            RegistrarSalida("No cambió la contraseña temporal; no ingresó al sistema");
                            Sesion.Cerrar();
                            txtContrasena.Clear();
                            return;
                        }
                    }
                }

                intentosFallidos = 0;
                txtContrasena.Clear();
                DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                Mensaje.Error(ex);
            }
            finally
            {
                Seguridad.Borrar(hash);
                Cursor = Cursors.Default;
                if (segundosEspera == 0)
                {
                    btnIngresar.Enabled = true;
                }
            }
        }

        private void EmpezarEspera()
        {
            segundosEspera = Math.Min(30, 1 << Math.Min(intentosFallidos - 1, 5));
            btnIngresar.Enabled = false;
            MostrarEspera();
            temporizadorEspera.Start();
        }

        private void ContarEspera(object sender, EventArgs e)
        {
            segundosEspera--;
            if (segundosEspera <= 0)
            {
                segundosEspera = 0;
                temporizadorEspera.Stop();
                lblEstado.Text = "";
                btnIngresar.Enabled = true;
                return;
            }
            MostrarEspera();
        }

        private void MostrarEspera()
        {
            lblEstado.Text = "Espere " + segundosEspera + (segundosEspera == 1 ? " segundo" : " segundos") + " para volver a intentar.";
        }

        private static void RegistrarSalida(string motivo)
        {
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
