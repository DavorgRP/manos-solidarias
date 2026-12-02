using System;
using System.Windows.Forms;

namespace ManosSolidarias
{
    public class Inactividad : IMessageFilter
    {
        private const int WM_KEYDOWN = 0x0100;
        private const int WM_SYSKEYDOWN = 0x0104;
        private const int WM_MOUSEMOVE = 0x0200;
        private const int WM_LBUTTONDOWN = 0x0201;
        private const int WM_RBUTTONDOWN = 0x0204;
        private const int WM_MOUSEWHEEL = 0x020A;

        private static readonly Inactividad filtro = new Inactividad();
        private static bool instalado;

        public static DateTime UltimaActividad = DateTime.Now;

        public static void Instalar()
        {
            if (!instalado)
            {
                Application.AddMessageFilter(filtro);
                instalado = true;
            }
            UltimaActividad = DateTime.Now;
        }

        public static double MinutosSinActividad
        {
            get { return (DateTime.Now - UltimaActividad).TotalMinutes; }
        }

        public bool PreFilterMessage(ref Message m)
        {
            if (m.Msg == WM_KEYDOWN || m.Msg == WM_SYSKEYDOWN || m.Msg == WM_MOUSEMOVE
                || m.Msg == WM_LBUTTONDOWN || m.Msg == WM_RBUTTONDOWN || m.Msg == WM_MOUSEWHEEL)
            {
                UltimaActividad = DateTime.Now;
            }
            return false;
        }
    }
}
