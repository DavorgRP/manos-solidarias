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

            // Mitad izquierda: presentación con degradado, dibujada a mano.
            Panel presentacion = new Panel();
            presentacion.Location = new Point(0, 0);
            presentacion.Size = new Size(400, 520);
            presentacion.Paint += PintarPresentacion;
            Controls.Add(presentacion);

            // Mitad derecha: el formulario.
            Label titulo = new Label();
            titulo.Text = "Iniciar sesión";
            titulo.Font = new Font("Segoe UI Semibold", 21F);
            titulo.ForeColor = Tema.Texto;
            titulo.AutoSize = true;
            titulo.Location = new Point(456, 96);
            Controls.Add(titulo);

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
            txtContrasena.MaxLength = 50;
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

            btnIngresar = Tema.BotonPrincipal("Ingresar", 340);
            btnIngresar.Height = 44;
            btnIngresar.Location = new Point(460, 392);
            btnIngresar.Click += Ingresar;
            Controls.Add(btnIngresar);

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
            Rectangle zona = new Rectangle(0, 0, 400, 520);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;

            using (LinearGradientBrush degradado = new LinearGradientBrush(zona, Tema.RojoVivo, Tema.Vino, 60F))
            {
                g.FillRectangle(degradado, zona);
            }

            // Círculos decorativos muy tenues.
            using (SolidBrush velo = new SolidBrush(Color.FromArgb(20, 255, 255, 255)))
            {
                g.FillEllipse(velo, 230, -90, 300, 300);
                g.FillEllipse(velo, -120, 360, 280, 280);
                g.FillEllipse(velo, 250, 400, 120, 120);
            }

            // Logotipo: cuadro blanco con la cruz roja.
            using (GraphicsPath cuadro = Tema.RutaRedondeada(new Rectangle(48, 150, 64, 64), 16))
            using (SolidBrush blanco = new SolidBrush(Color.White))
            using (SolidBrush rojo = new SolidBrush(Tema.Rojo))
            {
                g.FillPath(blanco, cuadro);
                g.FillRectangle(rojo, 75, 165, 10, 34);
                g.FillRectangle(rojo, 63, 177, 34, 10);
            }

            using (Font fuenteNombre = new Font("Segoe UI Semibold", 25F))
            using (Font fuenteLema = new Font("Segoe UI", 11.5F))
            using (SolidBrush blanco = new SolidBrush(Color.White))
            using (SolidBrush suave = new SolidBrush(Color.FromArgb(225, 255, 255, 255)))
            {
                g.DrawString("Manos Solidarias", fuenteNombre, blanco, 42, 232);
                g.DrawString("Pastoral Social Cáritas Bolivia", fuenteLema, suave, 48, 284);
                g.DrawString("Juntos llevamos ayuda a quien más lo necesita", Tema.FuentePequena, suave, 48, 462);
            }
        }

        private void Ingresar(object sender, EventArgs e)
        {
            if (txtUsuario.Text.Trim() == "" || txtContrasena.Text == "")
            {
                Mensaje.Aviso("Escriba su usuario y su contraseña.");
                return;
            }

            btnIngresar.Enabled = false;
            try
            {
                DataTable tabla = BaseDatos.Consultar("sp_IniciarSesion",
                    BaseDatos.Texto("@NombreUsuario", 30, txtUsuario.Text),
                    BaseDatos.Texto("@Contrasena", 50, txtContrasena.Text));

                if (tabla.Rows.Count == 0)
                {
                    Mensaje.Aviso("Usuario o contraseña incorrectos, o el usuario está desactivado.");
                    txtContrasena.Clear();
                    btnIngresar.Enabled = true;
                    txtContrasena.Focus();
                    return;
                }

                DataRow fila = tabla.Rows[0];
                Sesion.IdUsuario = Convert.ToInt32(fila["Id Usuario"]);
                Sesion.NombreCompleto = fila["Nombre Completo"].ToString();
                Sesion.Rol = fila["Rol"].ToString();
                Sesion.Nivel = Convert.ToInt32(fila["Nivel"]);
                Sesion.IdSucursal = Convert.ToInt32(fila["Id Sucursal"]);
                Sesion.Sucursal = fila["Sucursal"].ToString();
                Sesion.IdDepartamento = Convert.ToInt32(fila["Id Departamento"]);
                Sesion.Departamento = fila["Departamento"].ToString();

                DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                Mensaje.Error(ex);
            }
            finally
            {
                btnIngresar.Enabled = true;
            }
        }
    }
}
