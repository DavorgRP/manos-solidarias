using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace ManosSolidarias
{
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
                using (SolidBrush brocha = new SolidBrush(activa ? Color.FromArgb(33, 101, 93) : Color.FromArgb(46, 255, 255, 255)))
                {
                    g.FillPath(brocha, ruta);
                    if (activa)
                    using (SolidBrush acento = new SolidBrush(Tema.Dorado))
                        g.FillRectangle(acento, 15, 12, 3, Height - 24);
                }
            }

            Color color = activa ? Color.White : (encima ? Color.White : Tema.MenuTextoSuave);
            TextRenderer.DrawText(g, Icono, Tema.FuenteIconos, new Rectangle(22, 0, 34, Height), color,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPadding);
            TextRenderer.DrawText(g, Text, activa ? Tema.FuenteNegrita : Font, new Rectangle(62, 0, Width - 78, Height), color,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis);
        }
    }
}
