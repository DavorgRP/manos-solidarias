using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace ManosSolidarias
{
    // Guarda lo que se ve en una grilla como archivo CSV que Excel abre directamente.
    public static class Exportador
    {
        public static void GrillaAExcel(DataGridView grilla, string nombreBase)
        {
            if (grilla.Rows.Count == 0)
            {
                Mensaje.Aviso("No hay datos para exportar.");
                return;
            }

            using (SaveFileDialog dialogo = new SaveFileDialog())
            {
                dialogo.Filter = "Archivo CSV para Excel (*.csv)|*.csv";
                dialogo.FileName = nombreBase + "_" + DateTime.Now.ToString("yyyyMMdd_HHmm") + ".csv";
                if (dialogo.ShowDialog() != DialogResult.OK)
                {
                    return;
                }

                try
                {
                    File.WriteAllText(dialogo.FileName, ArmarTexto(grilla), new UTF8Encoding(true));
                    Mensaje.Exito("Archivo guardado en:\n" + dialogo.FileName);
                }
                catch (IOException)
                {
                    Mensaje.Aviso("No se pudo guardar el archivo. Si lo tiene abierto en Excel, ciérrelo e intente de nuevo.");
                }
                catch (UnauthorizedAccessException)
                {
                    Mensaje.Aviso("No tiene permiso para guardar en esa carpeta. Elija otra, por ejemplo Documentos.");
                }
            }
        }

        private static string ArmarTexto(DataGridView grilla)
        {
            List<DataGridViewColumn> columnas = new List<DataGridViewColumn>();
            foreach (DataGridViewColumn columna in grilla.Columns)
            {
                if (columna.Visible)
                {
                    columnas.Add(columna);
                }
            }

            StringBuilder texto = new StringBuilder();
            for (int c = 0; c < columnas.Count; c++)
            {
                texto.Append(Celda(columnas[c].HeaderText));
                texto.Append(c < columnas.Count - 1 ? ";" : "\r\n");
            }
            foreach (DataGridViewRow fila in grilla.Rows)
            {
                if (fila.IsNewRow)
                {
                    continue;
                }
                for (int c = 0; c < columnas.Count; c++)
                {
                    texto.Append(Celda(fila.Cells[columnas[c].Index].Value));
                    texto.Append(c < columnas.Count - 1 ? ";" : "\r\n");
                }
            }
            return texto.ToString();
        }

        private static string Celda(object valor)
        {
            if (valor == null || valor == DBNull.Value)
            {
                return "";
            }
            if (valor is DateTime)
            {
                DateTime fecha = (DateTime)valor;
                return fecha.ToString(fecha.TimeOfDay == TimeSpan.Zero ? "dd/MM/yyyy" : "dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture);
            }
            if (valor is bool)
            {
                return (bool)valor ? "Sí" : "No";
            }
            if (valor is decimal)
            {
                return ((decimal)valor).ToString("0.##", CultureInfo.CurrentCulture);
            }
            if (!(valor is string))
            {
                return Convert.ToString(valor, CultureInfo.CurrentCulture);
            }

            string texto = (string)valor;
            // Un texto que empieza con estos signos Excel lo tomaría como fórmula.
            if (texto.Length > 0 && (texto[0] == '=' || texto[0] == '+' || texto[0] == '@'))
            {
                texto = "'" + texto;
            }
            if (texto.IndexOf(';') >= 0 || texto.IndexOf('"') >= 0 || texto.IndexOf('\n') >= 0 || texto.IndexOf('\r') >= 0)
            {
                texto = "\"" + texto.Replace("\"", "\"\"") + "\"";
            }
            return texto;
        }
    }
}
