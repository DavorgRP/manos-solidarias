using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace ManosSolidarias
{
    public class BotonRedondo : Button
    {
        public bool EsPrincipal;

        private bool encima;
        private bool presionado;

        public BotonRedondo()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            BackColor = Color.White;
            Cursor = Cursors.Hand;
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
            presionado = false;
            Invalidate();
            base.OnMouseLeave(e);
        }

        protected override void OnMouseDown(MouseEventArgs mevent)
        {
            if (mevent.Button == MouseButtons.Left)
            {
                presionado = true;
                Invalidate();
            }
            base.OnMouseDown(mevent);
        }

        protected override void OnMouseUp(MouseEventArgs mevent)
        {
            presionado = false;
            Invalidate();
            base.OnMouseUp(mevent);
        }

        protected override void OnEnabledChanged(EventArgs e)
        {
            Invalidate();
            base.OnEnabledChanged(e);
        }

        protected override void OnPaint(PaintEventArgs pevent)
        {
            Graphics g = pevent.Graphics;
            g.Clear(Tema.FondoDe(this));
            if (Width < 8 || Height < 8) return;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Color relleno;
            Color borde;
            Color texto;
            if (EsPrincipal)
            {
                if (!Enabled)
                {
                    relleno = Tema.Borde;
                }
                else if (presionado)
                {
                    relleno = Tema.PrimarioPresionado;
                }
                else
                {
                    relleno = encima ? Tema.PrimarioOscuro : Tema.Primario;
                }
                borde = relleno;
                texto = Enabled ? Color.White : Tema.TextoSuave;
            }
            else
            {
                bool resaltado = Enabled && (encima || presionado);
                if (!Enabled)
                {
                    relleno = Tema.Crema;
                }
                else if (presionado)
                {
                    relleno = Tema.PrimarioClaro;
                }
                else
                {
                    relleno = encima ? Tema.PrimarioMuyClaro : BackColor;
                }
                borde = resaltado ? Tema.Primario : (Enabled ? Tema.BordeFuerte : Tema.Borde);
                texto = resaltado ? Tema.PrimarioOscuro : (Enabled ? Tema.Texto : Tema.TextoSuave);
            }

            Rectangle marco = new Rectangle(0, 0, Width - 1, Height - 1);
            int radio = Math.Min(10, (Height - 1) / 2);
            using (GraphicsPath ruta = Tema.RutaRedondeada(marco, radio))
            using (Pen lapiz = new Pen(borde))
            {
                if (EsPrincipal && Enabled && !presionado)
                {
                    using (LinearGradientBrush degradado = new LinearGradientBrush(new Rectangle(0, 0, Width, Height),
                        encima ? Tema.Primario : Tema.PrimarioVivo, encima ? Tema.PrimarioOscuro : Tema.Primario, 90F))
                    {
                        g.FillPath(degradado, ruta);
                    }
                }
                else
                {
                    using (SolidBrush brocha = new SolidBrush(relleno))
                    {
                        g.FillPath(brocha, ruta);
                    }
                }
                g.DrawPath(lapiz, ruta);
            }

            if (Focused && ShowFocusCues)
            {
                Rectangle interior = new Rectangle(3, 3, Width - 7, Height - 7);
                using (GraphicsPath rutaFoco = Tema.RutaRedondeada(interior, Math.Max(2, radio - 3)))
                using (Pen lapizFoco = new Pen(EsPrincipal ? Color.White : Tema.Primario))
                {
                    lapizFoco.DashStyle = DashStyle.Dot;
                    g.DrawPath(lapizFoco, rutaFoco);
                }
            }

            TextRenderer.DrawText(g, Text, Font, ClientRectangle, texto,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter |
                TextFormatFlags.EndEllipsis | TextFormatFlags.SingleLine);
        }
    }
}
