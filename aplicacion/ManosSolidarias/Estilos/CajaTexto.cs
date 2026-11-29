using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace ManosSolidarias
{
    // Caja de texto con borde gris suave que se vuelve rojo mientras se escribe en ella.
    // Windows dibuja el borde de las cajas siempre en negro; aquí se vuelve a pintar encima con los colores del tema.
    public class CajaTexto : TextBox
    {
        private const int WM_PAINT = 0x000F;
        private const int WM_NCPAINT = 0x0085;

        [DllImport("user32.dll")]
        private static extern IntPtr GetWindowDC(IntPtr ventana);

        [DllImport("user32.dll")]
        private static extern int ReleaseDC(IntPtr ventana, IntPtr contexto);

        protected override void WndProc(ref Message m)
        {
            base.WndProc(ref m);
            if (m.Msg == WM_NCPAINT || m.Msg == WM_PAINT)
            {
                PintarBorde();
            }
        }

        protected override void OnEnter(EventArgs e)
        {
            base.OnEnter(e);
            PintarBorde();
        }

        protected override void OnLeave(EventArgs e)
        {
            base.OnLeave(e);
            PintarBorde();
        }

        protected override void OnSizeChanged(EventArgs e)
        {
            base.OnSizeChanged(e);
            PintarBorde();
        }

        private void PintarBorde()
        {
            // Las cajas sin borde (las que van dentro de un marco redondeado) no se tocan.
            if (BorderStyle != BorderStyle.FixedSingle || !IsHandleCreated || Width < 2 || Height < 2)
            {
                return;
            }

            IntPtr contexto = GetWindowDC(Handle);
            if (contexto == IntPtr.Zero)
            {
                return;
            }
            try
            {
                using (Graphics g = Graphics.FromHdc(contexto))
                using (Pen lapiz = new Pen(Focused ? Tema.Rojo : Tema.BordeFuerte))
                {
                    g.DrawRectangle(lapiz, 0, 0, Width - 1, Height - 1);
                }
            }
            finally
            {
                ReleaseDC(Handle, contexto);
            }
        }
    }
}
