using System.Drawing;
using System.Windows.Forms;

namespace ManosSolidarias
{
    public class FormBase : Form
    {
        protected Label lblTitulo;
        // Barra roja corta debajo del título de cada módulo.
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

        // Los módulos que arman una lista antes de registrar (entregas, donaciones, solicitudes)
        // avisan aquí si hay algo sin guardar, para preguntar antes de salir del módulo.
        public virtual bool TieneCambiosPendientes
        {
            get { return false; }
        }

        // Lleva directamente a una tarea del módulo (por ejemplo, la pestaña de lotes vencidos).
        // Lo usan las notificaciones y las tarjetas de Inicio; cada módulo atiende las tareas que conoce.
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
