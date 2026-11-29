using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace ManosSolidarias
{
    // Botón de esquinas redondeadas que se dibuja a sí mismo.
    // Principal: relleno rojo (la acción más importante de la pantalla).
    // Secundario: fondo claro con borde gris (acciones de apoyo); respeta BackColor.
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
                    relleno = Tema.RojoPresionado;
                }
                else
                {
                    relleno = encima ? Tema.RojoOscuro : Tema.Rojo;
                }
                borde = relleno;
                texto = Enabled ? Color.White : Tema.TextoSuave;
            }
            else
            {
                // Secundario: blanco con borde gris; al pasar el ratón se tiñe de rojo claro, con borde y texto rojos.
                bool resaltado = Enabled && (encima || presionado);
                if (!Enabled)
                {
                    relleno = Tema.Crema;
                }
                else if (presionado)
                {
                    relleno = Tema.RojoClaro;
                }
                else
                {
                    relleno = encima ? Tema.RojoMuyClaro : BackColor;
                }
                borde = resaltado ? Tema.Rojo : (Enabled ? Tema.BordeFuerte : Tema.Borde);
                texto = resaltado ? Tema.RojoOscuro : (Enabled ? Tema.Texto : Tema.TextoSuave);
            }

            Rectangle marco = new Rectangle(0, 0, Width - 1, Height - 1);
            int radio = Math.Min(9, (Height - 1) / 2);
            using (GraphicsPath ruta = Tema.RutaRedondeada(marco, radio))
            using (Pen lapiz = new Pen(borde))
            {
                if (EsPrincipal && Enabled && !presionado)
                {
                    // El botón principal tiene un degradado suave: más vivo arriba, más profundo abajo.
                    using (LinearGradientBrush degradado = new LinearGradientBrush(new Rectangle(0, 0, Width, Height),
                        encima ? Tema.Rojo : Tema.RojoVivo, encima ? Tema.RojoOscuro : Tema.Rojo, 90F))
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

            // Marca visible para quien usa el teclado (Tab).
            if (Focused && ShowFocusCues)
            {
                Rectangle interior = new Rectangle(3, 3, Width - 7, Height - 7);
                using (GraphicsPath rutaFoco = Tema.RutaRedondeada(interior, Math.Max(2, radio - 3)))
                using (Pen lapizFoco = new Pen(EsPrincipal ? Color.White : Tema.Rojo))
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
