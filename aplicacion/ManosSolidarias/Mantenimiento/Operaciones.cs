using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace ManosSolidarias
{
    // Registrar, modificar y eliminar un registro de cualquier tabla.
    // Lo usan el módulo Mantenimiento y también Familias y Administración, para que
    // la advertencia al eliminar y las ventanas de edición sean las mismas en todo el sistema.
    public static class Operaciones
    {
        // Devuelve true si se registró. idCreado queda en 0 si el procedimiento no devuelve el Id.
        public static bool Nuevo(IWin32Window ventana, Entidad entidad, int? idPadre, out int idCreado)
        {
            idCreado = 0;
            try
            {
                using (FormEditar formulario = new FormEditar(entidad, null, idPadre, null))
                {
                    if (formulario.ShowDialog(ventana) == DialogResult.OK)
                    {
                        idCreado = formulario.IdCreado;
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                Mensaje.Error(ex);
            }
            return false;
        }

        // fila = fila de la grilla; solo se usa cuando la tabla no tiene sp_Obtener (puede ser null).
        public static bool Modificar(IWin32Window ventana, Entidad entidad, int id, int? idPadre, DataRow fila)
        {
            try
            {
                Dictionary<string, object> valores = new Dictionary<string, object>();
                if (entidad.SpObtener != null)
                {
                    DataTable actual = BaseDatos.Consultar(entidad.SpObtener, BaseDatos.P(entidad.ParamId, id));
                    if (actual.Rows.Count == 0)
                    {
                        Mensaje.Aviso("El registro ya no existe. Actualice la lista.");
                        return false;
                    }
                    foreach (DataColumn columna in actual.Columns)
                    {
                        valores[columna.ColumnName] = actual.Rows[0][columna];
                    }
                }
                else if (fila != null)
                {
                    foreach (Campo c in entidad.Campos)
                    {
                        if (c.ColumnaGrilla != null && fila.Table.Columns.Contains(c.ColumnaGrilla))
                        {
                            valores[c.Nombre] = fila[c.ColumnaGrilla];
                        }
                    }
                }

                using (FormEditar formulario = new FormEditar(entidad, id, idPadre, valores))
                {
                    return formulario.ShowDialog(ventana) == DialogResult.OK;
                }
            }
            catch (Exception ex)
            {
                Mensaje.Error(ex);
                return false;
            }
        }

        // Siempre advierte antes de eliminar. resumen = datos del registro, para que se vea bien qué se elimina.
        public static bool Eliminar(IWin32Window ventana, Entidad entidad, int id, string resumen)
        {
            List<SqlParameter> ps = new List<SqlParameter>();
            ps.Add(BaseDatos.P(entidad.ParamId, id));
            if (entidad.UsuarioEliminar != null)
            {
                ps.Add(BaseDatos.P(entidad.UsuarioEliminar, Sesion.IdUsuario));
            }

            if (entidad.EliminarSimple)
            {
                if (!Mensaje.ConfirmarPeligro("¿Está seguro de que quiere eliminar este registro?\n\n" + resumen
                    + "\nEsta acción no se puede deshacer."))
                {
                    return false;
                }
            }
            else
            {
                using (FormConfirmarEliminar advertencia = new FormConfirmarEliminar(entidad.Singular, resumen))
                {
                    if (advertencia.ShowDialog(ventana) != DialogResult.OK)
                    {
                        return false;
                    }
                    ps.Add(BaseDatos.P("@Motivo", advertencia.Motivo));
                    ps.Add(BaseDatos.P("@Contrasena", advertencia.Contrasena));
                }
            }

            try
            {
                DataTable resultado = BaseDatos.EjecutarConResultado(entidad.SpEliminar, ps.ToArray());

                // Usuarios y sucursales devuelven un mensaje: "se eliminó" o "quedó desactivado".
                if (resultado.Rows.Count > 0 && resultado.Columns.Contains("Resultado"))
                {
                    Mensaje.Exito(Convert.ToString(resultado.Rows[0]["Resultado"]));
                }
                else
                {
                    Mensaje.Exito("El registro fue eliminado.");
                }
                return true;
            }
            catch (Exception ex)
            {
                Mensaje.Error(ex);
                return false;
            }
        }

        // Texto con los primeros datos de una fila, para mostrar en la advertencia.
        public static string Resumen(DataRow fila)
        {
            StringBuilder texto = new StringBuilder();
            int mostradas = 0;
            foreach (DataColumn columna in fila.Table.Columns)
            {
                if (mostradas == 8)
                {
                    break;
                }
                object valor = fila[columna];
                if (valor == DBNull.Value)
                {
                    continue;
                }
                string dato;
                if (valor is DateTime)
                {
                    dato = ((DateTime)valor).ToString("dd/MM/yyyy");
                }
                else if (valor is bool)
                {
                    dato = (bool)valor ? "Sí" : "No";
                }
                else
                {
                    dato = Convert.ToString(valor);
                }
                texto.Append(columna.ColumnName).Append(": ").Append(dato).Append("\r\n");
                mostradas++;
            }
            return texto.ToString();
        }
    }
}
