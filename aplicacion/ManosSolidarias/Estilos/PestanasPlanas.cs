using System;
using System.Drawing;
using System.Windows.Forms;

namespace ManosSolidarias
{
    // Pestañas planas: la elegida va en rojo, sobre una pastilla rosada y con una línea roja debajo.
    public class PestanasPlanas : TabControl
    {
        public PestanasPlanas()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            SizeMode = TabSizeMode.Fixed;
            ItemSize = new Size(140, 38);
        }

        // Todas las pestañas toman el ancho de la que tiene el texto más largo.
        protected override void OnControlAdded(ControlEventArgs e)
        {
            base.OnControlAdded(e);
            int ancho = 110;
            foreach (TabPage pagina in TabPages)
            {
                int medida = TextRenderer.MeasureText(pagina.Text, Tema.FuenteNegrita).Width + 36;
                if (medida > ancho)
                {
                    ancho = medida;
                }
            }
            ItemSize = new Size(ancho, 38);
        }

        protected override void OnSelectedIndexChanged(EventArgs e)
        {
            base.OnSelectedIndexChanged(e);
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(Tema.FondoDe(this));
            if (TabCount == 0)
            {
                return;
            }

            int abajo = GetTabRect(0).Bottom;
            using (Pen lapiz = new Pen(Tema.Borde))
            {
                g.DrawLine(lapiz, 0, abajo, Width, abajo);
            }

            for (int i = 0; i < TabCount; i++)
            {
                Rectangle zona = GetTabRect(i);
                bool elegida = i == SelectedIndex;
                if (elegida)
                {
                    g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                    Rectangle pastilla = new Rectangle(zona.Left + 6, zona.Top + 5, zona.Width - 12, zona.Height - 11);
                    using (System.Drawing.Drawing2D.GraphicsPath ruta = Tema.RutaRedondeada(pastilla, 8))
                    using (SolidBrush fondoElegida = new SolidBrush(Tema.RojoClaro))
                    {
                        g.FillPath(fondoElegida, ruta);
                    }
                    g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.None;
                }
                TextRenderer.DrawText(g, TabPages[i].Text, elegida ? Tema.FuenteNegrita : Tema.Fuente, zona,
                    elegida ? Tema.RojoOscuro : Tema.TextoSuave,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis);
                if (elegida)
                {
                    using (SolidBrush brocha = new SolidBrush(Tema.Rojo))
                    {
                        g.FillRectangle(brocha, zona.Left + 10, abajo - 2, zona.Width - 20, 3);
                    }
                }
            }
        }
    }
}
