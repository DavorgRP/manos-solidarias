using System.Drawing;
using System.Windows.Forms;

namespace ManosSolidarias
{
    // Ventana con la lista de una tabla "hija": los integrantes de una familia, los productos de una donación
    // o de una entrega, y los lotes de una transferencia.
    public class FormTablaHija : Form
    {
        public FormTablaHija(Entidad entidad, int idPadre, string subtitulo)
        {
            Text = "Manos Solidarias - " + entidad.Titulo;
            ClientSize = new Size(940, 540);
            MinimumSize = new Size(700, 420);
            StartPosition = FormStartPosition.CenterParent;
            MinimizeBox = false;
            ShowInTaskbar = false;
            BackColor = Color.White;
            Font = Tema.Fuente;
            ForeColor = Tema.Texto;
            Padding = new Padding(16, 12, 16, 12);

            Label titulo = new Label();
            titulo.Text = entidad.Titulo + "  ·  " + subtitulo;
            titulo.Font = Tema.FuenteSubtitulo;
            titulo.ForeColor = Tema.Texto;
            titulo.Dock = DockStyle.Top;
            titulo.Height = 38;

            ControlTabla tabla = new ControlTabla(entidad, idPadre);
            tabla.Dock = DockStyle.Fill;

            Controls.Add(tabla);
            Controls.Add(titulo);

            Load += delegate { tabla.Recargar(); };
        }
    }
}
