using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace ManosSolidarias
{
    // Opción del menú lateral rojo: icono + texto en blanco. La opción activa se dibuja como una pastilla blanca con letra roja.
    public class OpcionMenu : Button
    {
        public string Icono = "";

        private bool activa;
        private bool encima;

        public OpcionMenu()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            BackColor = Tema.Menu;
            Font = new Font("Segoe UI", 10.5F);
            Size = new Size(230, 44);
            Cursor = Cursors.Hand;
        }

        public bool Activa
        {
            get { return activa; }
            set
            {
                activa = value;
                Invalidate();
            }
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            encima = true;
            Invalidate();
            base.OnMouseEnter(e);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            encima = false;
            Invalidate();
            base.OnMouseLeave(e);
        }

        protected override void OnPaint(PaintEventArgs pevent)
        {
            Graphics g = pevent.Graphics;

            // El fondo continúa el degradado del menú: se pinta el tramo que corresponde a la altura de esta opción.
            if (Parent != null && Parent.Height > 0)
            {
                using (LinearGradientBrush fondo = new LinearGradientBrush(new Rectangle(0, -Top - 1, Width, Parent.Height + 2),
                    Tema.MenuArriba, Tema.MenuAbajo, 90F))
                {
                    g.FillRectangle(fondo, ClientRectangle);
                }
            }
            else
            {
                g.Clear(Tema.Menu);
            }
            g.SmoothingMode = SmoothingMode.AntiAlias;

            if (activa || encima || Focused && ShowFocusCues)
            {
                Rectangle pastilla = new Rectangle(12, 3, Width - 25, Height - 7);
                using (GraphicsPath ruta = Tema.RutaRedondeada(pastilla, 10))
                using (SolidBrush brocha = new SolidBrush(activa ? Color.White : Color.FromArgb(46, 255, 255, 255)))
                {
                    g.FillPath(brocha, ruta);
                }
            }

            Color color = activa ? Tema.Rojo : (encima ? Color.White : Tema.MenuTextoSuave);
            TextRenderer.DrawText(g, Icono, Tema.FuenteIconos, new Rectangle(22, 0, 34, Height), color,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPadding);
            TextRenderer.DrawText(g, Text, activa ? Tema.FuenteNegrita : Font, new Rectangle(62, 0, Width - 78, Height), color,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis);
        }
    }
}
