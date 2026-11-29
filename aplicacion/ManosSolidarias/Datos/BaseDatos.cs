using System;
using System.Data;
using System.IO;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace ManosSolidarias
{
    public static class BaseDatos
    {
        public const string ArchivoConexion = "conexion.txt";

        private const string CadenaPorDefecto =
            "Server=localhost;Database=ManosSolidariasDB_V10;Integrated Security=True;TrustServerCertificate=True;Connect Timeout=10;";

        public static string CadenaConexion = LeerCadenaConexion();

        public delegate void OperacionEnTransaccion(SqlConnection conexion, SqlTransaction transaccion);

        // Si junto al programa existe "conexion.txt", se usa la primera línea que no esté vacía
        // ni empiece con #. Así se cambia de servidor sin volver a compilar.
        private static string LeerCadenaConexion()
        {
            try
            {
                string ruta = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, ArchivoConexion);
                if (File.Exists(ruta))
                {
                    foreach (string linea in File.ReadAllLines(ruta))
                    {
                        string texto = linea.Trim();
                        if (texto != "" && !texto.StartsWith("#"))
                        {
                            return texto;
                        }
                    }
                }
            }
            catch (IOException)
            {
            }
            catch (UnauthorizedAccessException)
            {
            }
            return CadenaPorDefecto;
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

        // Ejecuta varias llamadas como una sola operación: si alguna falla, no se guarda ninguna.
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

        // Ejecuta un procedimiento que guarda datos y devuelve su primer resultado (o una tabla vacía).
        // Lee todos los resultados, para que cualquier error del procedimiento llegue al programa.
        public static DataTable EjecutarConResultado(string procedimiento, params SqlParameter[] parametros)
        {
            DataSet resultados = ConsultarVarios(procedimiento, parametros);
            if (resultados.Tables.Count > 0)
            {
                return resultados.Tables[0];
            }
            return new DataTable();
        }

        // Parámetro sin tipo fijo (lo usa el mantenimiento general). null se envía como NULL.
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
