using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace ManosSolidarias
{
    public enum TipoMensaje
    {
        Exito,
        Aviso,
        Pregunta,
        Peligro,
        Error
    }

    public class FormMensaje : Form
    {
        private const int Ancho = 480;
        private const int XTexto = 84;
        private const int AnchoTexto = Ancho - XTexto - 24;

        private readonly TipoMensaje tipo;

        public FormMensaje(TipoMensaje tipo, string texto)
        {
            this.tipo = tipo;
            if (texto == null)
            {
                texto = "";
            }

            SuspendLayout();
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;

            Text = "Manos Solidarias";
            Font = Tema.Fuente;
            ForeColor = Tema.Texto;
            BackColor = Color.White;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            ShowIcon = false;
            StartPosition = FormStartPosition.CenterParent;

            int dpi = DeviceDpi <= 0 ? 96 : DeviceDpi;
            Size medida = TextRenderer.MeasureText(texto, Tema.Fuente, new Size(AnchoTexto * dpi / 96, 10000),
                TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix);
            int altoTexto = Math.Min(380, Math.Max(24, medida.Height * 96 / dpi + 8));

            Panel insignia = new Panel();
            insignia.BackColor = Color.White;
            insignia.Location = new Point(24, 22);
            insignia.Size = new Size(44, 44);
            insignia.Paint += PintarInsignia;
            Controls.Add(insignia);

            Label lblTitulo = new Label();
            lblTitulo.Text = TituloDe(tipo);
            lblTitulo.Font = Tema.FuenteSubtitulo;
            lblTitulo.ForeColor = Tema.Texto;
            lblTitulo.AutoSize = true;
            lblTitulo.Location = new Point(XTexto - 3, 20);
            Controls.Add(lblTitulo);

            Label lblTexto = new Label();
            lblTexto.Text = texto;
            lblTexto.Font = Tema.Fuente;
            lblTexto.ForeColor = Tema.Texto;
            lblTexto.UseMnemonic = false;
            lblTexto.AutoSize = false;
            lblTexto.Location = new Point(XTexto, 52);
            lblTexto.Size = new Size(AnchoTexto, altoTexto);
            Controls.Add(lblTexto);

            Panel pie = new Panel();
            pie.BackColor = Tema.Crema;
            pie.Location = new Point(0, 52 + altoTexto + 18);
            pie.Size = new Size(Ancho, 62);
            Controls.Add(pie);

            if (tipo == TipoMensaje.Pregunta || tipo == TipoMensaje.Peligro)
            {
                Button btnNo = Tema.BotonSecundario("No", 120);
                btnNo.BackColor = Color.White;
                btnNo.Location = new Point(Ancho - 24 - 120, 12);
                btnNo.DialogResult = DialogResult.No;
                pie.Controls.Add(btnNo);

                Button btnSi = Tema.BotonPrincipal(tipo == TipoMensaje.Peligro ? "Sí, continuar" : "Sí", 140);
                btnSi.Location = new Point(Ancho - 24 - 120 - 12 - 140, 12);
                btnSi.DialogResult = DialogResult.Yes;
                pie.Controls.Add(btnSi);

                CancelButton = btnNo;
                if (tipo == TipoMensaje.Peligro)
                {
                    AcceptButton = btnNo;
                    ActiveControl = btnNo;
                }
                else
                {
                    AcceptButton = btnSi;
                    ActiveControl = btnSi;
                }
            }
            else
            {
                Button btnEntendido = Tema.BotonPrincipal("Entendido", 140);
                btnEntendido.Location = new Point(Ancho - 24 - 140, 12);
                btnEntendido.DialogResult = DialogResult.OK;
                pie.Controls.Add(btnEntendido);

                AcceptButton = btnEntendido;
                CancelButton = btnEntendido;
                ActiveControl = btnEntendido;
            }

            ClientSize = new Size(Ancho, 52 + altoTexto + 18 + 62);

            ResumeLayout(false);
            PerformLayout();
        }

        private static string TituloDe(TipoMensaje tipo)
        {
            switch (tipo)
            {
                case TipoMensaje.Exito:
                    return "Listo";
                case TipoMensaje.Pregunta:
                    return "Confirme la acción";
                case TipoMensaje.Peligro:
                    return "¿Está seguro?";
                case TipoMensaje.Error:
                    return "Ocurrió un problema";
                default:
                    return "Atención";
            }
        }

        private void PintarInsignia(object sender, PaintEventArgs e)
        {
            Control insignia = (Control)sender;
            Color fondo;
            Color color;
            string icono;
            switch (tipo)
            {
                case TipoMensaje.Exito:
                    fondo = Tema.VerdeClaro;
                    color = Tema.Verde;
                    icono = "";
                    break;
                case TipoMensaje.Pregunta:
                    fondo = Tema.AzulClaro;
                    color = Tema.Azul;
                    icono = "";
                    break;
                case TipoMensaje.Aviso:
                    fondo = Tema.AmbarClaro;
                    color = Tema.Ambar;
                    icono = "";
                    break;
                case TipoMensaje.Peligro:
                    fondo = Tema.RojoClaro;
                    color = Tema.Rojo;
                    icono = "";
                    break;
                default:
                    fondo = Tema.RojoClaro;
                    color = Tema.Rojo;
                    icono = "";
                    break;
            }

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (SolidBrush brocha = new SolidBrush(fondo))
            {
                e.Graphics.FillEllipse(brocha, 0, 0, insignia.Width - 1, insignia.Height - 1);
            }
            TextRenderer.DrawText(e.Graphics, icono, Tema.FuenteIconosGrande, new Rectangle(0, 0, insignia.Width, insignia.Height), color,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPadding);
        }
    }
}
