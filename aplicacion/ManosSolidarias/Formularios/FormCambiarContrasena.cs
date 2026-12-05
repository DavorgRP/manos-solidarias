using System;
using System.Drawing;
using System.Windows.Forms;

namespace ManosSolidarias
{
    public class FormCambiarContrasena : Form
    {
        private readonly string claveActualConocida;
        private readonly TextBox txtActual;
        private readonly TextBox txtNueva;
        private readonly TextBox txtRepetir;
        private readonly Label lblRevision;
        private readonly Button btnGuardar;

        public FormCambiarContrasena(bool obligatorio, string claveActualConocida)
        {
            this.claveActualConocida = claveActualConocida;

            SuspendLayout();
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            Text = "Manos Solidarias - " + (obligatorio ? "Cree su contraseña" : "Cambiar mi contraseña");
            Font = Tema.Fuente;
            ForeColor = Tema.Texto;
            BackColor = Tema.Crema;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = obligatorio;
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(520, 520);

            Panel cabecera = new Panel();
            cabecera.Dock = DockStyle.Top;
            cabecera.Height = 66;
            cabecera.BackColor = Tema.Menu;

            Label titulo = new Label();
            titulo.Text = obligatorio ? "Por seguridad, cree su propia contraseña" : "Cambiar mi contraseña";
            titulo.Font = Tema.FuenteSubtitulo;
            titulo.ForeColor = Color.White;
            titulo.AutoSize = true;
            titulo.Location = new Point(18, 22);
            cabecera.Controls.Add(titulo);

            Panel tarjeta = Tema.Tarjeta("Usuario: " + Sesion.NombreUsuario, 16, 80, 488, 370);
            int y = 48;

            Label explicacion = Tema.Nota(obligatorio
                ? "Ingresó con una contraseña temporal. Escriba una nueva que solo usted conozca."
                : "Escriba su contraseña actual y la nueva.", 460);
            explicacion.Height = 40;
            explicacion.Location = new Point(14, y);
            tarjeta.Controls.Add(explicacion);
            y += 44;

            if (claveActualConocida == null)
            {
                txtActual = CajaClave();
                AgregarFila(tarjeta, "Contraseña actual", txtActual, ref y);
            }

            txtNueva = CajaClave();
            txtNueva.TextChanged += Revisar;
            AgregarFila(tarjeta, "Contraseña nueva", txtNueva, ref y);

            txtRepetir = CajaClave();
            txtRepetir.TextChanged += Revisar;
            AgregarFila(tarjeta, "Repita la contraseña nueva", txtRepetir, ref y);

            CheckBox chkMostrar = Tema.Casilla("Mostrar contraseñas");
            chkMostrar.Font = Tema.FuentePequena;
            chkMostrar.ForeColor = Tema.TextoSuave;
            chkMostrar.Location = new Point(14, y);
            chkMostrar.CheckedChanged += delegate
            {
                txtNueva.UseSystemPasswordChar = !chkMostrar.Checked;
                txtRepetir.UseSystemPasswordChar = !chkMostrar.Checked;
                if (txtActual != null)
                {
                    txtActual.UseSystemPasswordChar = !chkMostrar.Checked;
                }
            };
            tarjeta.Controls.Add(chkMostrar);
            y += 30;

            Label reglas = Tema.Nota("Reglas: al menos " + Seguridad.LargoMinimo + " caracteres con MAYÚSCULA, minúscula, número y símbolo, " +
                "o una frase de " + Seguridad.LargoFrase + " caracteres o más. Sin su nombre de usuario, sin 1234 ni abcd " +
                "y sin palabras como admin o password.", 460);
            reglas.Height = 58;
            reglas.Location = new Point(14, y);
            tarjeta.Controls.Add(reglas);
            y += 62;

            lblRevision = Tema.Nota("", 460);
            lblRevision.Font = Tema.FuenteNegrita;
            lblRevision.Height = 40;
            lblRevision.Location = new Point(14, y);
            tarjeta.Controls.Add(lblRevision);

            Button btnCancelar = Tema.BotonSecundario(obligatorio ? "Salir sin ingresar" : "Cancelar", 180);
            btnCancelar.Location = new Point(134, 466);
            btnCancelar.DialogResult = DialogResult.Cancel;

            btnGuardar = Tema.BotonPrincipal("Guardar contraseña", 180);
            btnGuardar.Location = new Point(324, 466);
            btnGuardar.Enabled = false;
            btnGuardar.Click += Guardar;

            Controls.Add(tarjeta);
            Controls.Add(btnCancelar);
            Controls.Add(btnGuardar);
            Controls.Add(cabecera);

            CancelButton = btnCancelar;
            AcceptButton = btnGuardar;
            ActiveControl = txtActual ?? txtNueva;

            FormClosed += delegate
            {
                txtNueva.Clear();
                txtRepetir.Clear();
                if (txtActual != null)
                {
                    txtActual.Clear();
                }
            };

            ResumeLayout(false);
            PerformLayout();
        }

        private static TextBox CajaClave()
        {
            TextBox caja = Tema.Caja(260);
            caja.UseSystemPasswordChar = true;
            caja.MaxLength = Seguridad.LargoMaximo;
            return caja;
        }

        private static void AgregarFila(Panel tarjeta, string texto, TextBox caja, ref int y)
        {
            Label etiqueta = Tema.Nota(texto, 190);
            etiqueta.Font = Tema.FuenteNegrita;
            etiqueta.ForeColor = Tema.Texto;
            etiqueta.Location = new Point(14, y + 4);
            tarjeta.Controls.Add(etiqueta);
            caja.Location = new Point(210, y);
            tarjeta.Controls.Add(caja);
            y += 40;
        }

        private void Revisar(object sender, EventArgs e)
        {
            string problema = Seguridad.RevisarContrasena(txtNueva.Text, Sesion.NombreUsuario);
            if (txtNueva.Text == "")
            {
                lblRevision.Text = "";
            }
            else if (problema != null)
            {
                lblRevision.Text = problema;
                lblRevision.ForeColor = Tema.Rojo;
            }
            else if (txtRepetir.Text != txtNueva.Text)
            {
                lblRevision.Text = "La contraseña cumple las reglas. Ahora repítala igual en la casilla de abajo.";
                lblRevision.ForeColor = Tema.TextoSuave;
            }
            else
            {
                lblRevision.Text = "✔ La contraseña cumple todas las reglas.";
                lblRevision.ForeColor = Tema.Verde;
            }
            btnGuardar.Enabled = problema == null && txtRepetir.Text == txtNueva.Text;
        }

        private void Guardar(object sender, EventArgs e)
        {
            string actual = claveActualConocida ?? txtActual.Text;
            string nueva = txtNueva.Text;

            if (actual == "")
            {
                Mensaje.Aviso("Escriba su contraseña actual.");
                txtActual.Focus();
                return;
            }
            if (nueva == actual)
            {
                Mensaje.Aviso("La contraseña nueva debe ser distinta de la actual.");
                txtNueva.Focus();
                return;
            }
            string problema = Seguridad.RevisarContrasena(nueva, Sesion.NombreUsuario);
            if (problema != null || nueva != txtRepetir.Text)
            {
                Mensaje.Aviso(problema ?? "Las dos contraseñas no son iguales.");
                return;
            }

            byte[] hashActual = null;
            byte[] hashNuevo = null;
            Cursor = Cursors.WaitCursor;
            btnGuardar.Enabled = false;
            try
            {
                hashActual = Seguridad.HashDeUsuario(Sesion.NombreUsuario, actual);
                byte[] sal = Seguridad.NuevaSal();
                hashNuevo = Seguridad.CalcularHash(nueva, sal, Seguridad.IteracionesPorDefecto);

                BaseDatos.Ejecutar("sp_CambiarContrasena",
                    BaseDatos.Entero("@IdUsuario", Sesion.IdUsuario),
                    BaseDatos.Binario("@ContrasenaSal", Seguridad.LargoSal, sal),
                    BaseDatos.Binario("@ContrasenaHash", Seguridad.LargoHash, hashNuevo),
                    BaseDatos.Entero("@Iteraciones", Seguridad.IteracionesPorDefecto),
                    BaseDatos.Entero("@IdUsuarioAdmin", Sesion.IdUsuario),
                    BaseDatos.Binario("@ContrasenaActualHash", Seguridad.LargoHash, hashActual));

                Mensaje.Exito("Su contraseña fue cambiada. Úsela la próxima vez que ingrese.");
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                Mensaje.Error(ex);
                btnGuardar.Enabled = true;
            }
            finally
            {
                Seguridad.Borrar(hashActual);
                Seguridad.Borrar(hashNuevo);
                Cursor = Cursors.Default;
            }
        }
    }
}
