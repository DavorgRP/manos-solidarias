using System.Drawing;
using System.Windows.Forms;

namespace ManosSolidarias
{
    public class FormBase : Form
    {
        protected Label lblTitulo;
        protected Panel acentoTitulo;

        public FormBase(string titulo)
        {
            SuspendLayout();
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Tema.Crema;
            Font = Tema.Fuente;
            ForeColor = Tema.Texto;
            FormBorderStyle = FormBorderStyle.None;
            AutoScroll = true;
            Tema.Sombras(this);

            lblTitulo = Tema.Titulo(titulo);
            lblTitulo.Location = new Point(18, 12);
            Controls.Add(lblTitulo);

            acentoTitulo = new Panel();
            acentoTitulo.BackColor = Tema.Rojo;
            acentoTitulo.Location = new Point(21, 50);
            acentoTitulo.Size = new Size(46, 4);
            Controls.Add(acentoTitulo);
        }

        public virtual bool TieneCambiosPendientes
        {
            get { return false; }
        }

        public virtual void IrATarea(string tarea)
        {
        }

        protected void TerminarDiseno()
        {
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
