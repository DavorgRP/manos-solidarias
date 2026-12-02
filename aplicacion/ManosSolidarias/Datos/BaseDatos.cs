using System;
using System.Data;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace ManosSolidarias
{
    public static class BaseDatos
    {
        public const string ArchivoConexion = "conexion.txt";

        private const string CadenaPorDefecto =
            "Server=localhost;Database=ManosSolidariasDB_V13;Integrated Security=True;Encrypt=True;TrustServerCertificate=True;" +
            "Connect Timeout=10;Application Name=Manos Solidarias V13;";

        private const string PrefijoCifrado = "cifrado:";
        private static readonly byte[] Entropia = Encoding.UTF8.GetBytes("ManosSolidarias-V12-conexion");

        public static string CadenaConexion = LeerCadenaConexion();

        public delegate void OperacionEnTransaccion(SqlConnection conexion, SqlTransaction transaccion);

        private static string LeerCadenaConexion()
        {
            try
            {
                string ruta = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, ArchivoConexion);
                if (File.Exists(ruta))
                {
                    string[] lineas = File.ReadAllLines(ruta);
                    for (int i = 0; i < lineas.Length; i++)
                    {
                        string texto = lineas[i].Trim();
                        if (texto == "" || texto.StartsWith("#"))
                        {
                            continue;
                        }
                        if (texto.StartsWith(PrefijoCifrado, StringComparison.OrdinalIgnoreCase))
                        {
                            return Descifrar(texto.Substring(PrefijoCifrado.Length));
                        }
                        if (TieneContrasena(texto))
                        {
                            GuardarCifrada(ruta, lineas, i, texto);
                        }
                        return texto;
                    }
                }
            }
            catch (IOException)
            {
            }
            catch (UnauthorizedAccessException)
            {
            }
            catch (CryptographicException)
            {
                MessageBox.Show("La conexión guardada en " + ArchivoConexion + " fue cifrada en otra computadora y aquí no se puede leer.\n\n" +
                    "Vuelva a escribir la conexión en ese archivo; el programa la cifrará otra vez.",
                    "Manos Solidarias", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (FormatException)
            {
            }
            return CadenaPorDefecto;
        }

        private static bool TieneContrasena(string cadena)
        {
            string minusculas = cadena.ToLowerInvariant().Replace(" ", "");
            return minusculas.Contains("password=") || minusculas.Contains("pwd=");
        }

        private static void GuardarCifrada(string ruta, string[] lineas, int indice, string cadena)
        {
            try
            {
                byte[] datos = Encoding.UTF8.GetBytes(cadena);
                byte[] cifrado = ProtectedData.Protect(datos, Entropia, DataProtectionScope.LocalMachine);
                Array.Clear(datos, 0, datos.Length);
                lineas[indice] = PrefijoCifrado + Convert.ToBase64String(cifrado);
                File.WriteAllLines(ruta, lineas, Encoding.UTF8);
            }
            catch (Exception)
            {
            }
        }

        private static string Descifrar(string base64)
        {
            byte[] datos = ProtectedData.Unprotect(Convert.FromBase64String(base64.Trim()), Entropia, DataProtectionScope.LocalMachine);
            try
            {
                return Encoding.UTF8.GetString(datos);
            }
            finally
            {
                Array.Clear(datos, 0, datos.Length);
            }
        }

        public static SqlConnection AbrirConexion()
        {
            Cursor.Current = Cursors.WaitCursor;
            SqlConnection conexion = new SqlConnection(CadenaConexion);
            try
            {
                conexion.Open();
            }
            catch
            {
                conexion.Dispose();
                throw;
            }
            return conexion;
        }

        public static void EnTransaccion(OperacionEnTransaccion operacion)
        {
            using (SqlConnection conexion = AbrirConexion())
            using (SqlTransaction transaccion = conexion.BeginTransaction())
            {
                try
                {
                    operacion(conexion, transaccion);
                    transaccion.Commit();
                }
                catch
                {
                    try
                    {
                        transaccion.Rollback();
                    }
                    catch (Exception)
                    {
                    }
                    throw;
                }
            }
        }

        private static SqlCommand CrearComando(SqlConnection conexion, SqlTransaction transaccion, string procedimiento, SqlParameter[] parametros)
        {
            SqlCommand comando = new SqlCommand(procedimiento, conexion, transaccion);
            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.AddRange(parametros);
            return comando;
        }

        public static DataTable Consultar(string procedimiento, params SqlParameter[] parametros)
        {
            DataTable tabla = new DataTable();
            using (SqlConnection conexion = AbrirConexion())
            using (SqlCommand comando = CrearComando(conexion, null, procedimiento, parametros))
            using (SqlDataAdapter adaptador = new SqlDataAdapter(comando))
            {
                adaptador.Fill(tabla);
            }
            return tabla;
        }

        public static DataSet ConsultarVarios(string procedimiento, params SqlParameter[] parametros)
        {
            DataSet resultados = new DataSet();
            using (SqlConnection conexion = AbrirConexion())
            using (SqlCommand comando = CrearComando(conexion, null, procedimiento, parametros))
            using (SqlDataAdapter adaptador = new SqlDataAdapter(comando))
            {
                adaptador.Fill(resultados);
            }
            return resultados;
        }

        public static object Escalar(string procedimiento, params SqlParameter[] parametros)
        {
            using (SqlConnection conexion = AbrirConexion())
            using (SqlCommand comando = CrearComando(conexion, null, procedimiento, parametros))
            {
                return comando.ExecuteScalar();
            }
        }

        public static void Ejecutar(string procedimiento, params SqlParameter[] parametros)
        {
            using (SqlConnection conexion = AbrirConexion())
            using (SqlCommand comando = CrearComando(conexion, null, procedimiento, parametros))
            {
                comando.ExecuteNonQuery();
            }
        }

        public static object Escalar(SqlConnection conexion, SqlTransaction transaccion, string procedimiento, params SqlParameter[] parametros)
        {
            using (SqlCommand comando = CrearComando(conexion, transaccion, procedimiento, parametros))
            {
                return comando.ExecuteScalar();
            }
        }

        public static void Ejecutar(SqlConnection conexion, SqlTransaction transaccion, string procedimiento, params SqlParameter[] parametros)
        {
            using (SqlCommand comando = CrearComando(conexion, transaccion, procedimiento, parametros))
            {
                comando.ExecuteNonQuery();
            }
        }

        public static DataTable EjecutarConResultado(string procedimiento, params SqlParameter[] parametros)
        {
            DataSet resultados = ConsultarVarios(procedimiento, parametros);
            if (resultados.Tables.Count > 0)
            {
                return resultados.Tables[0];
            }
            return new DataTable();
        }

        public static SqlParameter P(string nombre, object valor)
        {
            SqlParameter parametro = new SqlParameter();
            parametro.ParameterName = nombre;
            parametro.Value = valor ?? DBNull.Value;
            return parametro;
        }

        public static SqlParameter Entero(string nombre, object valor)
        {
            SqlParameter parametro = new SqlParameter(nombre, SqlDbType.Int);
            parametro.Value = valor ?? DBNull.Value;
            return parametro;
        }

        public static SqlParameter Texto(string nombre, int tamano, string valor)
        {
            SqlParameter parametro = new SqlParameter(nombre, SqlDbType.VarChar, tamano);
            if (valor == null || valor.Trim() == "")
            {
                parametro.Value = DBNull.Value;
            }
            else
            {
                parametro.Value = valor.Trim();
            }
            return parametro;
        }

        public static SqlParameter Binario(string nombre, int tamano, byte[] valor)
        {
            SqlParameter parametro = new SqlParameter(nombre, SqlDbType.VarBinary, tamano);
            parametro.Value = (object)valor ?? DBNull.Value;
            return parametro;
        }

        public static SqlParameter Decimal(string nombre, decimal valor)
        {
            SqlParameter parametro = new SqlParameter(nombre, SqlDbType.Decimal);
            parametro.Precision = 10;
            parametro.Scale = 2;
            parametro.Value = valor;
            return parametro;
        }

        public static SqlParameter Fecha(string nombre, object valor)
        {
            SqlParameter parametro = new SqlParameter(nombre, SqlDbType.Date);
            parametro.Value = valor ?? DBNull.Value;
            return parametro;
        }

        public static SqlParameter Bit(string nombre, bool valor)
        {
            SqlParameter parametro = new SqlParameter(nombre, SqlDbType.Bit);
            parametro.Value = valor;
            return parametro;
        }
    }
}
