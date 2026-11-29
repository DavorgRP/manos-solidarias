using System;
using System.Globalization;
using System.Threading;
using System.Windows.Forms;

namespace ManosSolidarias
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += delegate (object sender, ThreadExceptionEventArgs e)
            {
                Mensaje.Error(e.Exception);
            };

            UsarFormatoDeBolivia();

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            while (true)
            {
                using (FormLogin login = new FormLogin())
                {
                    if (login.ShowDialog() != DialogResult.OK)
                    {
                        break;
                    }
                }

                bool cerroSesion;
                using (FormPrincipal principal = new FormPrincipal())
                {
                    Application.Run(principal);
                    cerroSesion = principal.CerroSesion;
                }

                if (!cerroSesion)
                {
                    break;
                }
            }
        }

        // Fechas (día/mes/año) y números iguales en todas las computadoras, sin depender de cómo esté configurado Windows.
        private static void UsarFormatoDeBolivia()
        {
            try
            {
                CultureInfo cultura = new CultureInfo("es-BO");
                CultureInfo.DefaultThreadCurrentCulture = cultura;
                CultureInfo.DefaultThreadCurrentUICulture = cultura;
                Thread.CurrentThread.CurrentCulture = cultura;
                Thread.CurrentThread.CurrentUICulture = cultura;
            }
            catch (CultureNotFoundException)
            {
            }
        }
    }
}
