using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace ManosSolidarias
{
    // Botón de notificaciones del encabezado, pensado para que las alertas no pasen desapercibidas:
    //  - Con alertas de importancia Alta: rojo, con campana, un círculo con la cantidad y un parpadeo suave.
    //  - Con avisos menos urgentes: ámbar, sin parpadeo.
    //  - Sin nada pendiente: blanco, con un visto verde.
    public class BotonAlerta : Button
    {
        private readonly Timer pulso = new Timer();
        private static readonly Font FuenteCantidad = new Font("Segoe UI Semibold", 9.5F);
        private int cantidad;
        private bool urgente;
        private bool fase;
        private bool encima;

        public BotonAlerta()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            BackColor = Color.White;
            Cursor = Cursors.Hand;
            Size = new Size(250, 40);

            pulso.Interval = 550;
            pulso.Tick += delegate
            {
                fase = !fase;
                Invalidate();
            };
        }

        // cantidad = avisos pendientes; urgente = alguno es de importancia Alta.
        public void Mostrar(int cantidad, bool urgente)
        {
            this.cantidad = cantidad;
            this.urgente = urgente;
            if (cantidad > 0 && urgente)
            {
                pulso.Start();
            }
            else
            {
                pulso.Stop();
                fase = false;
            }
            Invalidate();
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

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                pulso.Stop();
                pulso.Dispose();
            }
            base.Dispose(disposing);
        }

        protected override void OnPaint(PaintEventArgs pevent)
        {
            Graphics g = pevent.Graphics;
            g.Clear(Tema.FondoDe(this));
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Color relleno;
            Color borde;
            Color texto;
            Color fondoCirculo;
            Color textoCirculo;
            string leyenda;
            string icono;

            if (cantidad == 0)
            {
                relleno = encima ? Tema.GrisEncima : Color.White;
                borde = Tema.BordeFuerte;
                texto = Tema.TextoSuave;
                fondoCirculo = Tema.VerdeClaro;
                textoCirculo = Tema.Verde;
                leyenda = "Sin notificaciones";
                icono = "";
            }
            else if (urgente)
            {
                relleno = fase || encima ? Tema.RojoOscuro : Tema.Rojo;
                borde = relleno;
                texto = Color.White;
                fondoCirculo = Color.White;
                textoCirculo = Tema.Rojo;
                leyenda = cantidad == 1 ? "Alerta pendiente" : "Alertas pendientes";
                icono = "";
            }
            else
            {
                relleno = encima ? Color.FromArgb(255, 236, 179) : Tema.AmbarClaro;
                borde = Tema.Ambar;
                texto = Color.FromArgb(133, 79, 11);
                fondoCirculo = Tema.Ambar;
                textoCirculo = Color.White;
                leyenda = cantidad == 1 ? "Aviso pendiente" : "Avisos pendientes";
                icono = "";
            }

            Rectangle marco = new Rectangle(0, 0, Width - 1, Height - 1);
            using (GraphicsPath ruta = Tema.RutaRedondeada(marco, 10))
            using (SolidBrush brocha = new SolidBrush(relleno))
            using (Pen lapiz = new Pen(borde))
            {
                g.FillPath(brocha, ruta);
                g.DrawPath(lapiz, ruta);
            }

            // Con alertas urgentes, un aro blanco aparece y desaparece para llamar la atención.
            if (cantidad > 0 && urgente && fase)
            {
                using (GraphicsPath aro = Tema.RutaRedondeada(new Rectangle(3, 3, Width - 7, Height - 7), 8))
                using (Pen lapizAro = new Pen(Color.FromArgb(190, 255, 255, 255), 1.6F))
                {
                    g.DrawPath(lapizAro, aro);
                }
            }

            TextRenderer.DrawText(g, icono, Tema.FuenteIconos, new Rectangle(8, 0, 34, Height), cantidad == 0 ? Tema.Verde : texto,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPadding);
            TextRenderer.DrawText(g, leyenda, Tema.FuenteNegrita, new Rectangle(44, 0, Width - 44 - 44, Height), texto,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis);

            if (cantidad > 0)
            {
                Rectangle circulo = new Rectangle(Width - 38, (Height - 26) / 2, 26, 26);
                using (SolidBrush brochaCirculo = new SolidBrush(fondoCirculo))
                {
                    g.FillEllipse(brochaCirculo, circulo);
                }
                TextRenderer.DrawText(g, cantidad > 99 ? "99+" : cantidad.ToString(), FuenteCantidad, circulo, textoCirculo,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPadding);
            }
        }
    }
}
