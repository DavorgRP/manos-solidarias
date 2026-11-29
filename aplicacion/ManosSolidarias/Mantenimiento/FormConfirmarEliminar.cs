using System;
using System.Drawing;
using System.Windows.Forms;

namespace ManosSolidarias
{
    // Advertencia antes de eliminar. Muestra qué se va a eliminar y exige tres cosas:
    // escribir el motivo, volver a escribir la contraseña y marcar que se entiende que no se puede deshacer.
    // Después todavía hace una última pregunta cuya respuesta por defecto es "No".
    public class FormConfirmarEliminar : Form
    {
        private readonly TextBox txtMotivo;
        private readonly TextBox txtClave;
        private readonly CheckBox chkEntiendo;
        private readonly Button btnEliminar;

        public string Motivo
        {
            get { return txtMotivo.Text.Trim(); }
        }

        public string Contrasena
        {
            get { return txtClave.Text; }
        }

        public FormConfirmarEliminar(string queEs, string resumen)
        {
            Text = "Manos Solidarias - Advertencia";
            Font = Tema.Fuente;
            ForeColor = Tema.Texto;
            BackColor = Tema.Crema;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(560, 560);

            Panel cabecera = new Panel();
            cabecera.Dock = DockStyle.Top;
            cabecera.Height = 66;
            cabecera.BackColor = Tema.Rojo;

            PictureBox icono = new PictureBox();
            icono.Image = SystemIcons.Warning.ToBitmap();
            icono.SizeMode = PictureBoxSizeMode.CenterImage;
            icono.Size = new Size(48, 48);
            icono.Location = new Point(14, 9);
            cabecera.Controls.Add(icono);

            Label titulo = new Label();
            titulo.Text = "¿Está seguro de que quiere eliminar este registro?";
            titulo.Font = Tema.FuenteSubtitulo;
            titulo.ForeColor = Color.White;
            titulo.AutoSize = true;
            titulo.Location = new Point(70, 22);
            cabecera.Controls.Add(titulo);

            Panel tarjeta = Tema.Tarjeta("Va a eliminar: " + queEs, 16, 80, 528, 404);

            TextBox txtResumen = Tema.Caja(500);
            txtResumen.Multiline = true;
            txtResumen.ReadOnly = true;
            txtResumen.ScrollBars = ScrollBars.Vertical;
            txtResumen.BackColor = Tema.FilaAlterna;
            txtResumen.Text = resumen;
            txtResumen.Location = new Point(14, 52);
            txtResumen.Height = 104;
            txtResumen.TabStop = false;
            tarjeta.Controls.Add(txtResumen);

            Label aviso = Tema.Nota("Esta acción no se puede deshacer y quedará en el historial con su usuario y el motivo.", 500);
            aviso.ForeColor = Tema.Rojo;
            aviso.Location = new Point(14, 162);
            tarjeta.Controls.Add(aviso);

            Label lblMotivo = Tema.Nota("1. Motivo de la eliminación (mínimo 10 caracteres)", 500);
            lblMotivo.Font = Tema.FuenteNegrita;
            lblMotivo.ForeColor = Tema.Texto;
            lblMotivo.Location = new Point(14, 192);
            tarjeta.Controls.Add(lblMotivo);

            txtMotivo = Tema.Caja(500);
            txtMotivo.Multiline = true;
            txtMotivo.Height = 56;
            txtMotivo.MaxLength = 200;
            txtMotivo.Location = new Point(14, 216);
            txtMotivo.TextChanged += Revisar;
            tarjeta.Controls.Add(txtMotivo);

            Label lblClave = Tema.Nota("2. Vuelva a escribir su contraseña para confirmar que es usted", 500);
            lblClave.Font = Tema.FuenteNegrita;
            lblClave.ForeColor = Tema.Texto;
            lblClave.Location = new Point(14, 284);
            tarjeta.Controls.Add(lblClave);

            txtClave = Tema.Caja(260);
            txtClave.UseSystemPasswordChar = true;
            txtClave.MaxLength = 50;
            txtClave.Location = new Point(14, 308);
            txtClave.TextChanged += Revisar;
            tarjeta.Controls.Add(txtClave);

            chkEntiendo = Tema.Casilla("3. Entiendo que el registro se eliminará y no se podrá recuperar");
            chkEntiendo.Font = Tema.FuenteNegrita;
            chkEntiendo.Location = new Point(14, 352);
            chkEntiendo.CheckedChanged += Revisar;
            tarjeta.Controls.Add(chkEntiendo);

            Button btnCancelar = Tema.BotonSecundario("No, cancelar", 180);
            btnCancelar.Location = new Point(174, 502);
            btnCancelar.DialogResult = DialogResult.Cancel;

            btnEliminar = Tema.BotonPrincipal("Sí, eliminar", 180);
            btnEliminar.Location = new Point(364, 502);
            btnEliminar.Enabled = false;
            btnEliminar.Click += Confirmar;

            Controls.Add(tarjeta);
            Controls.Add(btnCancelar);
            Controls.Add(btnEliminar);
            Controls.Add(cabecera);

            // Escape cancela. No hay botón por defecto: para eliminar hay que hacer clic a propósito.
            CancelButton = btnCancelar;
            ActiveControl = txtMotivo;
        }

        // El botón "Sí, eliminar" solo se habilita cuando se cumplieron los tres pasos.
        private void Revisar(object sender, EventArgs e)
        {
            btnEliminar.Enabled = Motivo.Length >= 10 && Contrasena.Length > 0 && chkEntiendo.Checked;
        }

        private void Confirmar(object sender, EventArgs e)
        {
            if (Mensaje.ConfirmarPeligro("Última confirmación.\n\n¿Eliminar definitivamente este registro?"))
            {
                DialogResult = DialogResult.OK;
                Close();
            }
        }
    }
}
