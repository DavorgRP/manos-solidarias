using System;
using System.IO;
using System.Text;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace ManosSolidarias
{
    public class AvisoUsuario : Exception
    {
        public AvisoUsuario(string texto) : base(texto)
        {
        }
    }

    public static class Mensaje
    {
        private const string TituloVentana = "Manos Solidarias";

        private static DialogResult Mostrar(TipoMensaje tipo, string texto)
        {
            bool pregunta = tipo == TipoMensaje.Pregunta || tipo == TipoMensaje.Peligro;
            try
            {
                using (FormMensaje ventana = new FormMensaje(tipo, texto))
                {
                    Form duena = Form.ActiveForm;
                    if (duena == null || duena.IsDisposed || duena.InvokeRequired)
                    {
                        ventana.StartPosition = FormStartPosition.CenterScreen;
                        ventana.ShowInTaskbar = true;
                        return ventana.ShowDialog();
                    }
                    return ventana.ShowDialog(duena);
                }
            }
            catch (Exception)
            {
                MessageBoxIcon icono = MessageBoxIcon.Warning;
                if (tipo == TipoMensaje.Exito)
                {
                    icono = MessageBoxIcon.Information;
                }
                else if (tipo == TipoMensaje.Pregunta)
                {
                    icono = MessageBoxIcon.Question;
                }
                else if (tipo == TipoMensaje.Error)
                {
                    icono = MessageBoxIcon.Error;
                }
                return MessageBox.Show(texto, TituloVentana, pregunta ? MessageBoxButtons.YesNo : MessageBoxButtons.OK, icono,
                    tipo == TipoMensaje.Peligro ? MessageBoxDefaultButton.Button2 : MessageBoxDefaultButton.Button1);
            }
        }

        public static void Exito(string texto)
        {
            Mostrar(TipoMensaje.Exito, texto);
        }

        public static void Aviso(string texto)
        {
            Mostrar(TipoMensaje.Aviso, texto);
        }

        public static bool Confirmar(string texto)
        {
            return Mostrar(TipoMensaje.Pregunta, texto) == DialogResult.Yes;
        }

        public static bool ConfirmarPeligro(string texto)
        {
            return Mostrar(TipoMensaje.Peligro, texto) == DialogResult.Yes;
        }

        public static void Error(Exception ex)
        {
            if (ex is AvisoUsuario)
            {
                Aviso(ex.Message);
                return;
            }

            SqlException errorSql = ex as SqlException;
            if (errorSql != null)
            {
                if (errorSql.Number >= 50000)
                {
                    Aviso(errorSql.Message);
                    return;
                }
                if (errorSql.Number == 2627 || errorSql.Number == 2601)
                {
                    Aviso("Ya existe un registro con esos datos (por ejemplo, el mismo carnet o el mismo nombre).");
                    return;
                }
                if (errorSql.Number == 547)
                {
                    Aviso("Algún dato no cumple las reglas de la base de datos. Revise los campos e intente de nuevo.");
                    return;
                }
                if (errorSql.Number == 515)
                {
                    Aviso("Falta completar un dato obligatorio.");
                    return;
                }
                if (errorSql.Number == 8152 || errorSql.Number == 2628)
                {
                    Aviso("Algún texto es más largo de lo permitido. Acórtelo e intente de nuevo.");
                    return;
                }
                if (errorSql.Number == -2)
                {
                    Mostrar(TipoMensaje.Error, "La base de datos tardó demasiado en responder. Espere un momento e intente de nuevo.");
                    return;
                }
                if (EsErrorDeConexion(errorSql.Number))
                {
                    string codigoConexion = Anotar(ex);
                    Mostrar(TipoMensaje.Error, "No se pudo conectar con la base de datos.\n\n" +
                        "Verifique que SQL Server esté encendido, que exista la base ManosSolidariasDB_V19 y que la conexión " +
                        "escrita en el archivo " + BaseDatos.ArchivoConexion + " (junto al programa) sea correcta.\n\n" +
                        "Código para soporte: " + codigoConexion);
                    return;
                }
                if (errorSql.Number == 229 || errorSql.Number == 230)
                {
                    Anotar(ex);
                    Aviso("Su cuenta de la base de datos no tiene permiso para esta acción.");
                    return;
                }
                string codigoSql = Anotar(ex);
                Mostrar(TipoMensaje.Error, "No se pudo trabajar con la base de datos.\n\nCódigo para soporte: " + codigoSql);
                return;
            }
            string codigo = Anotar(ex);
            Mostrar(TipoMensaje.Error, "Ocurrió un error inesperado.\n\nCódigo para soporte: " + codigo);
        }

        private static string Anotar(Exception ex)
        {
            string codigo = DateTime.Now.ToString("yyyyMMdd-HHmmss");
            try
            {
                string carpeta = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ManosSolidarias");
                Directory.CreateDirectory(carpeta);
                string ruta = Path.Combine(carpeta, "errores.log");
                FileInfo archivo = new FileInfo(ruta);
                if (archivo.Exists && archivo.Length > 1024 * 1024)
                {
                    archivo.Delete();
                }
                File.AppendAllText(ruta, "[" + codigo + "] usuario " + Sesion.IdUsuario + Environment.NewLine + ex + Environment.NewLine + Environment.NewLine,
                    Encoding.UTF8);
            }
            catch (Exception)
            {
            }
            return codigo;
        }

        private static bool EsErrorDeConexion(int numero)
        {
            int[] numeros = { -1, 2, 26, 40, 53, 233, 258, 1225, 4060, 10053, 10054, 10060, 10061, 11001, 18452, 18456 };
            return Array.IndexOf(numeros, numero) >= 0;
        }
    }
}
