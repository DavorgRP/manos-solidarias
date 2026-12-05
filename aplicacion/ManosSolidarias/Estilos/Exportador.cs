using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Security;
using System.Text;
using System.Windows.Forms;

namespace ManosSolidarias
{
    public static class Exportador
    {
        public static void GrillaAExcel(DataGridView grilla, string nombreBase)
        {
            List<string> encabezados = new List<string>();
            List<int> indices = new List<int>();
            List<DataGridViewColumn> columnas = new List<DataGridViewColumn>();
            foreach (DataGridViewColumn columna in grilla.Columns)
            {
                if (columna.Visible)
                {
                    columnas.Add(columna);
                }
            }
            columnas.Sort((a, b) => a.DisplayIndex.CompareTo(b.DisplayIndex));
            foreach (DataGridViewColumn columna in columnas)
            {
                encabezados.Add(columna.HeaderText);
                indices.Add(columna.Index);
            }

            List<object[]> filas = new List<object[]>();
            foreach (DataGridViewRow fila in grilla.Rows)
            {
                if (fila.IsNewRow)
                {
                    continue;
                }
                object[] valores = new object[indices.Count];
                for (int c = 0; c < indices.Count; c++)
                {
                    valores[c] = fila.Cells[indices[c]].Value;
                }
                filas.Add(valores);
            }
            Guardar(encabezados, filas, nombreBase);
        }

        public static void TablaAExcel(DataTable tabla, string nombreBase)
        {
            List<string> encabezados = new List<string>();
            foreach (DataColumn columna in tabla.Columns)
            {
                encabezados.Add(columna.ColumnName);
            }
            List<object[]> filas = new List<object[]>();
            foreach (DataRow fila in tabla.Rows)
            {
                filas.Add(fila.ItemArray);
            }
            Guardar(encabezados, filas, nombreBase);
        }

        private static void Guardar(List<string> encabezados, List<object[]> filas, string nombreBase)
        {
            if (filas.Count == 0)
            {
                Mensaje.Aviso("No hay datos para exportar.");
                return;
            }

            using (SaveFileDialog dialogo = new SaveFileDialog())
            {
                dialogo.Filter = "Libro de Excel (*.xlsx)|*.xlsx|Archivo CSV para Excel (*.csv)|*.csv";
                dialogo.FilterIndex = 1;
                dialogo.FileName = NombreArchivo(nombreBase) + "_" + DateTime.Now.ToString("yyyyMMdd_HHmm");
                dialogo.DefaultExt = "xlsx";
                dialogo.AddExtension = true;
                if (dialogo.ShowDialog() != DialogResult.OK)
                {
                    return;
                }

                try
                {
                    if (dialogo.FileName.EndsWith(".csv", StringComparison.OrdinalIgnoreCase))
                    {
                        File.WriteAllText(dialogo.FileName, ArmarCsv(encabezados, filas), new UTF8Encoding(true));
                    }
                    else
                    {
                        EscribirXlsx(dialogo.FileName, nombreBase, encabezados, filas);
                    }
                    Mensaje.Exito(filas.Count + " fila(s) guardadas en:\n" + dialogo.FileName);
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

        private static string NombreArchivo(string texto)
        {
            StringBuilder limpio = new StringBuilder();
            foreach (char letra in texto)
            {
                limpio.Append(Array.IndexOf(Path.GetInvalidFileNameChars(), letra) >= 0 || letra == ' ' ? '_' : letra);
            }
            return limpio.ToString();
        }

        private static string NombreHoja(string texto)
        {
            StringBuilder limpio = new StringBuilder();
            foreach (char letra in texto)
            {
                if ("[]:*?/\\".IndexOf(letra) < 0)
                {
                    limpio.Append(letra);
                }
            }
            string nombre = limpio.ToString().Replace('_', ' ').Trim();
            if (nombre == "")
            {
                nombre = "Datos";
            }
            return nombre.Length > 31 ? nombre.Substring(0, 31) : nombre;
        }

        private static void EscribirXlsx(string ruta, string titulo, List<string> encabezados, List<object[]> filas)
        {
            if (File.Exists(ruta))
            {
                File.Delete(ruta);
            }
            using (FileStream archivo = new FileStream(ruta, FileMode.CreateNew))
            using (ZipArchive zip = new ZipArchive(archivo, ZipArchiveMode.Create))
            {
                Parte(zip, "[Content_Types].xml",
                    "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>" +
                    "<Types xmlns=\"http://schemas.openxmlformats.org/package/2006/content-types\">" +
                    "<Default Extension=\"rels\" ContentType=\"application/vnd.openxmlformats-package.relationships+xml\"/>" +
                    "<Default Extension=\"xml\" ContentType=\"application/xml\"/>" +
                    "<Override PartName=\"/xl/workbook.xml\" ContentType=\"application/vnd.openxmlformats-officedocument.spreadsheetml.sheet.main+xml\"/>" +
                    "<Override PartName=\"/xl/worksheets/sheet1.xml\" ContentType=\"application/vnd.openxmlformats-officedocument.spreadsheetml.worksheet+xml\"/>" +
                    "<Override PartName=\"/xl/styles.xml\" ContentType=\"application/vnd.openxmlformats-officedocument.spreadsheetml.styles+xml\"/>" +
                    "</Types>");
                Parte(zip, "_rels/.rels",
                    "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>" +
                    "<Relationships xmlns=\"http://schemas.openxmlformats.org/package/2006/relationships\">" +
                    "<Relationship Id=\"rId1\" Type=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument\" Target=\"xl/workbook.xml\"/>" +
                    "</Relationships>");
                Parte(zip, "xl/workbook.xml",
                    "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>" +
                    "<workbook xmlns=\"http://schemas.openxmlformats.org/spreadsheetml/2006/main\" xmlns:r=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships\">" +
                    "<sheets><sheet name=\"" + Xml(NombreHoja(titulo)) + "\" sheetId=\"1\" r:id=\"rId1\"/></sheets>" +
                    "<definedNames><definedName name=\"_xlnm._FilterDatabase\" localSheetId=\"0\" hidden=\"1\">'" + Xml(NombreHoja(titulo).Replace("'", "''")) + "'!$A$1:$" + Columna(encabezados.Count - 1) + "$" + (filas.Count + 1) + "</definedName></definedNames>" +
                    "</workbook>");
                Parte(zip, "xl/_rels/workbook.xml.rels",
                    "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>" +
                    "<Relationships xmlns=\"http://schemas.openxmlformats.org/package/2006/relationships\">" +
                    "<Relationship Id=\"rId1\" Type=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships/worksheet\" Target=\"worksheets/sheet1.xml\"/>" +
                    "<Relationship Id=\"rId2\" Type=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships/styles\" Target=\"styles.xml\"/>" +
                    "</Relationships>");
                Parte(zip, "xl/styles.xml",
                    "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>" +
                    "<styleSheet xmlns=\"http://schemas.openxmlformats.org/spreadsheetml/2006/main\">" +
                    "<numFmts count=\"3\"><numFmt numFmtId=\"164\" formatCode=\"dd/mm/yyyy\"/><numFmt numFmtId=\"165\" formatCode=\"dd/mm/yyyy hh:mm\"/><numFmt numFmtId=\"166\" formatCode=\"#,##0.00\"/></numFmts>" +
                    "<fonts count=\"2\"><font><sz val=\"11\"/><name val=\"Calibri\"/></font><font><b/><sz val=\"11\"/><color rgb=\"FFFFFFFF\"/><name val=\"Calibri\"/></font></fonts>" +
                    "<fills count=\"3\"><fill><patternFill patternType=\"none\"/></fill><fill><patternFill patternType=\"gray125\"/></fill>" +
                    "<fill><patternFill patternType=\"solid\"><fgColor rgb=\"FF116F63\"/><bgColor indexed=\"64\"/></patternFill></fill></fills>" +
                    "<borders count=\"1\"><border><left/><right/><top/><bottom/><diagonal/></border></borders>" +
                    "<cellStyleXfs count=\"1\"><xf numFmtId=\"0\" fontId=\"0\" fillId=\"0\" borderId=\"0\"/></cellStyleXfs>" +
                    "<cellXfs count=\"6\">" +
                    "<xf numFmtId=\"0\" fontId=\"0\" fillId=\"0\" borderId=\"0\" xfId=\"0\"/>" +
                    "<xf numFmtId=\"0\" fontId=\"1\" fillId=\"2\" borderId=\"0\" xfId=\"0\" applyFont=\"1\" applyFill=\"1\" applyAlignment=\"1\"><alignment vertical=\"center\" wrapText=\"1\"/></xf>" +
                    "<xf numFmtId=\"164\" fontId=\"0\" fillId=\"0\" borderId=\"0\" xfId=\"0\" applyNumberFormat=\"1\"/>" +
                    "<xf numFmtId=\"165\" fontId=\"0\" fillId=\"0\" borderId=\"0\" xfId=\"0\" applyNumberFormat=\"1\"/>" +
                    "<xf numFmtId=\"166\" fontId=\"0\" fillId=\"0\" borderId=\"0\" xfId=\"0\" applyNumberFormat=\"1\"/>" +
                    "<xf numFmtId=\"1\" fontId=\"0\" fillId=\"0\" borderId=\"0\" xfId=\"0\" applyNumberFormat=\"1\"/>" +
                    "</cellXfs>" +
                    "<cellStyles count=\"1\"><cellStyle name=\"Normal\" xfId=\"0\" builtinId=\"0\"/></cellStyles>" +
                    "</styleSheet>");
                Parte(zip, "xl/worksheets/sheet1.xml", Hoja(encabezados, filas));
            }
        }

        private static string Hoja(List<string> encabezados, List<object[]> filas)
        {
            int[] anchos = new int[encabezados.Count];
            for (int c = 0; c < encabezados.Count; c++)
            {
                anchos[c] = encabezados[c].Length + 4;
            }

            StringBuilder datos = new StringBuilder();
            datos.Append("<row r=\"1\" ht=\"24\" customHeight=\"1\">");
            for (int c = 0; c < encabezados.Count; c++)
            {
                datos.Append("<c r=\"").Append(Columna(c)).Append("1\" s=\"1\" t=\"inlineStr\"><is><t>").Append(Xml(encabezados[c])).Append("</t></is></c>");
            }
            datos.Append("</row>");

            for (int f = 0; f < filas.Count; f++)
            {
                int numero = f + 2;
                datos.Append("<row r=\"").Append(numero).Append("\">");
                for (int c = 0; c < encabezados.Count; c++)
                {
                    object valor = filas[f][c];
                    if (valor == null || valor == DBNull.Value)
                    {
                        continue;
                    }
                    string referencia = Columna(c) + numero;
                    string texto;
                    if (valor is DateTime)
                    {
                        DateTime fecha = (DateTime)valor;
                        bool conHora = fecha.TimeOfDay != TimeSpan.Zero;
                        datos.Append("<c r=\"").Append(referencia).Append("\" s=\"").Append(conHora ? 3 : 2).Append("\"><v>")
                             .Append((fecha - new DateTime(1899, 12, 30)).TotalDays.ToString(CultureInfo.InvariantCulture)).Append("</v></c>");
                        texto = conHora ? "00/00/0000 00:00" : "00/00/0000";
                    }
                    else if (valor is int || valor is long || valor is short || valor is byte)
                    {
                        texto = Convert.ToString(valor, CultureInfo.InvariantCulture);
                        datos.Append("<c r=\"").Append(referencia).Append("\" s=\"5\"><v>").Append(texto).Append("</v></c>");
                    }
                    else if (valor is decimal || valor is double || valor is float)
                    {
                        decimal numeroDecimal = Convert.ToDecimal(valor, CultureInfo.InvariantCulture);
                        bool entero = numeroDecimal == Math.Truncate(numeroDecimal);
                        datos.Append("<c r=\"").Append(referencia).Append("\" s=\"").Append(entero ? 5 : 4).Append("\"><v>")
                             .Append(numeroDecimal.ToString(CultureInfo.InvariantCulture)).Append("</v></c>");
                        texto = numeroDecimal.ToString("#,##0.00", CultureInfo.InvariantCulture);
                    }
                    else
                    {
                        texto = valor is bool ? ((bool)valor ? "Sí" : "No") : Convert.ToString(valor, CultureInfo.CurrentCulture);
                        datos.Append("<c r=\"").Append(referencia).Append("\" t=\"inlineStr\"><is><t xml:space=\"preserve\">").Append(Xml(texto)).Append("</t></is></c>");
                    }
                    anchos[c] = Math.Max(anchos[c], Math.Min(texto.Length + 2, 60));
                }
                datos.Append("</row>");
            }

            StringBuilder hoja = new StringBuilder();
            hoja.Append("<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>");
            hoja.Append("<worksheet xmlns=\"http://schemas.openxmlformats.org/spreadsheetml/2006/main\">");
            hoja.Append("<sheetViews><sheetView workbookViewId=\"0\"><pane ySplit=\"1\" topLeftCell=\"A2\" activePane=\"bottomLeft\" state=\"frozen\"/></sheetView></sheetViews>");
            hoja.Append("<cols>");
            for (int c = 0; c < anchos.Length; c++)
            {
                hoja.Append("<col min=\"").Append(c + 1).Append("\" max=\"").Append(c + 1).Append("\" width=\"").Append(anchos[c]).Append("\" customWidth=\"1\"/>");
            }
            hoja.Append("</cols>");
            hoja.Append("<sheetData>").Append(datos).Append("</sheetData>");
            hoja.Append("<autoFilter ref=\"A1:").Append(Columna(encabezados.Count - 1)).Append(filas.Count + 1).Append("\"/>");
            hoja.Append("</worksheet>");
            return hoja.ToString();
        }

        private static void Parte(ZipArchive zip, string nombre, string contenido)
        {
            ZipArchiveEntry entrada = zip.CreateEntry(nombre, CompressionLevel.Optimal);
            using (StreamWriter escritor = new StreamWriter(entrada.Open(), new UTF8Encoding(false)))
            {
                escritor.Write(contenido);
            }
        }

        private static string Columna(int indice)
        {
            string letras = "";
            indice++;
            while (indice > 0)
            {
                int resto = (indice - 1) % 26;
                letras = (char)('A' + resto) + letras;
                indice = (indice - 1) / 26;
            }
            return letras;
        }

        private static string Xml(string texto)
        {
            StringBuilder limpio = new StringBuilder();
            foreach (char letra in texto)
            {
                if (letra == '\t' || letra == '\n' || letra == '\r' || letra >= ' ')
                {
                    limpio.Append(letra);
                }
            }
            return SecurityElement.Escape(limpio.ToString());
        }

        private static string ArmarCsv(List<string> encabezados, List<object[]> filas)
        {
            StringBuilder texto = new StringBuilder();
            for (int c = 0; c < encabezados.Count; c++)
            {
                texto.Append(Celda(encabezados[c]));
                texto.Append(c < encabezados.Count - 1 ? ";" : "\r\n");
            }
            foreach (object[] fila in filas)
            {
                for (int c = 0; c < encabezados.Count; c++)
                {
                    texto.Append(Celda(fila[c]));
                    texto.Append(c < encabezados.Count - 1 ? ";" : "\r\n");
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
            if (texto.Length > 0 && (texto[0] == '=' || texto[0] == '+' || texto[0] == '-' || texto[0] == '@'))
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
