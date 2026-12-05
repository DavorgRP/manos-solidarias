using System;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Reflection;
using System.Windows.Forms;

namespace ManosSolidarias
{
    public static class Tema
    {
        public static readonly Color Rojo = Color.FromArgb(184, 62, 53);
        public static readonly Color RojoOscuro = Color.FromArgb(150, 45, 41);
        public static readonly Color RojoPresionado = Color.FromArgb(128, 41, 35);
        public static readonly Color RojoVivo = Color.FromArgb(231, 111, 81);
        public static readonly Color RojoClaro = Color.FromArgb(252, 229, 223);
        public static readonly Color RojoMuyClaro = Color.FromArgb(255, 244, 239);
        public static readonly Color Crema = Color.FromArgb(243, 247, 246);
        public static readonly Color Texto = Color.FromArgb(24, 43, 46);
        public static readonly Color TextoSuave = Color.FromArgb(82, 105, 108);
        public static readonly Color Borde = Color.FromArgb(220, 232, 230);
        public static readonly Color BordeFuerte = Color.FromArgb(174, 195, 192);
        public static readonly Color GrisEncima = Color.FromArgb(231, 244, 240);
        public static readonly Color FilaAlterna = Color.FromArgb(247, 250, 249);
        public static readonly Color EncabezadoGrilla = Color.FromArgb(235, 243, 241);
        public static readonly Color Verde = Color.FromArgb(35, 120, 78);
        public static readonly Color VerdeClaro = Color.FromArgb(227, 243, 232);
        public static readonly Color Ambar = Color.FromArgb(148, 99, 20);
        public static readonly Color AmbarClaro = Color.FromArgb(255, 241, 210);
        public static readonly Color Menu = Color.FromArgb(15, 44, 48);
        public static readonly Color MenuArriba = Color.FromArgb(19, 53, 57);
        public static readonly Color MenuAbajo = Color.FromArgb(10, 35, 40);
        public static readonly Color MenuEncima = Color.FromArgb(38, 89, 88);
        public static readonly Color MenuTextoSuave = Color.FromArgb(203, 224, 222);
        public static readonly Color Vino = Color.FromArgb(10, 35, 40);
        public static readonly Color Azul = Color.FromArgb(40, 102, 125);
        public static readonly Color AzulClaro = Color.FromArgb(228, 240, 245);
        public static readonly Color Turquesa = Color.FromArgb(22, 119, 109);
        public static readonly Color TurquesaClaro = Color.FromArgb(221, 243, 237);
        public static readonly Color Morado = Color.FromArgb(118, 83, 124);
        public static readonly Color MoradoClaro = Color.FromArgb(241, 232, 243);
        public static readonly Color GrisEtiqueta = Color.FromArgb(234, 236, 232);

        public static readonly Color Primario = Color.FromArgb(17, 111, 99);
        public static readonly Color PrimarioOscuro = Color.FromArgb(12, 86, 77);
        public static readonly Color PrimarioPresionado = Color.FromArgb(8, 66, 60);
        public static readonly Color PrimarioVivo = Color.FromArgb(23, 127, 112);
        public static readonly Color PrimarioClaro = Color.FromArgb(214, 239, 230);
        public static readonly Color PrimarioMuyClaro = Color.FromArgb(237, 248, 244);
        public static readonly Color Dorado = Color.FromArgb(231, 188, 107);
        public static readonly Color Salvia = Color.FromArgb(168, 213, 186);
        public static readonly Color Coral = Color.FromArgb(231, 111, 81);

        public static readonly Font Fuente = new Font("Segoe UI", 10F);
        public static readonly Font FuenteNegrita = new Font("Segoe UI Semibold", 10F);
        public static readonly Font FuenteTitulo = new Font("Segoe UI Semibold", 20F);
        public static readonly Font FuenteSubtitulo = new Font("Segoe UI Semibold", 11.5F);
        public static readonly Font FuentePequena = new Font("Segoe UI", 9F);
        public static readonly Font FuenteIconos = new Font("Segoe MDL2 Assets", 12F);
        public static readonly Font FuenteIconosGrande = new Font("Segoe MDL2 Assets", 15F);

        public static Button BotonPrincipal(string texto, int ancho)
        {
            BotonRedondo boton = new BotonRedondo();
            boton.EsPrincipal = true;
            boton.Text = texto;
            boton.Size = new Size(ancho, 38);
            boton.Font = FuenteNegrita;
            return boton;
        }

        public static Button BotonSecundario(string texto, int ancho)
        {
            BotonRedondo boton = new BotonRedondo();
            boton.Text = texto;
            boton.Size = new Size(ancho, 38);
            boton.Font = FuenteNegrita;
            return boton;
        }

        public static Color FondoDe(Control control)
        {
            Color fondo = control.Parent == null ? Crema : control.Parent.BackColor;
            return fondo.A < 255 ? Color.White : fondo;
        }

        public static GraphicsPath RutaRedondeada(Rectangle marco, int radio)
        {
            radio = Math.Max(1, Math.Min(radio, Math.Min(marco.Width, marco.Height) / 2));
            int diametro = radio * 2;
            GraphicsPath ruta = new GraphicsPath();
            ruta.AddArc(marco.X, marco.Y, diametro, diametro, 180, 90);
            ruta.AddArc(marco.Right - diametro, marco.Y, diametro, diametro, 270, 90);
            ruta.AddArc(marco.Right - diametro, marco.Bottom - diametro, diametro, diametro, 0, 90);
            ruta.AddArc(marco.X, marco.Bottom - diametro, diametro, diametro, 90, 90);
            ruta.CloseFigure();
            return ruta;
        }

        public static void Redondear(Control panel, int radio)
        {
            EventHandler recortar = delegate
            {
                if (panel.Width < radio * 2 || panel.Height < radio * 2)
                {
                    return;
                }
                using (GraphicsPath forma = RutaRedondeada(new Rectangle(0, 0, panel.Width, panel.Height), radio))
                {
                    Region anterior = panel.Region;
                    panel.Region = new Region(forma);
                    if (anterior != null) anterior.Dispose();
                }
            };
            panel.SizeChanged += recortar;
            recortar(panel, EventArgs.Empty);

            panel.Paint += delegate (object sender, PaintEventArgs e)
            {
                if (panel.Width < 3 || panel.Height < 3) return;
                Rectangle marco = new Rectangle(0, 0, panel.Width - 1, panel.Height - 1);
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (GraphicsPath ruta = RutaRedondeada(marco, radio))
                using (Pen lapiz = new Pen(Borde))
                {
                    e.Graphics.DrawPath(lapiz, ruta);
                }
            };
        }

        public static void Sombras(Control contenedor)
        {
            contenedor.Paint += delegate (object sender, PaintEventArgs e)
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                foreach (Control hijo in contenedor.Controls)
                {
                    if (!hijo.Visible || !"tarjeta".Equals(hijo.Tag))
                    {
                        continue;
                    }
                    for (int capa = 5; capa >= 1; capa--)
                    {
                        Rectangle marco = new Rectangle(hijo.Left - capa, hijo.Top - capa + 3, hijo.Width + capa * 2 - 1, hijo.Height + capa * 2 - 1);
                        using (GraphicsPath ruta = RutaRedondeada(marco, 12 + capa))
                        using (SolidBrush brocha = new SolidBrush(Color.FromArgb(5, 15, 54, 55)))
                        {
                            e.Graphics.FillPath(brocha, ruta);
                        }
                    }
                }
            };
        }

        public static Panel CajaRedondeada(TextBox caja, int ancho)
        {
            Panel marco = new Panel();
            marco.BackColor = Color.White;
            marco.Size = new Size(ancho, 40);
            marco.Cursor = Cursors.IBeam;

            caja.BorderStyle = BorderStyle.None;
            caja.Location = new Point(12, 10);
            caja.Width = ancho - 24;
            marco.Controls.Add(caja);

            marco.Paint += delegate (object sender, PaintEventArgs e)
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (GraphicsPath ruta = RutaRedondeada(new Rectangle(0, 0, marco.Width - 1, marco.Height - 1), 8))
                using (Pen lapiz = new Pen(caja.Focused ? Primario : BordeFuerte, caja.Focused ? 1.6F : 1F))
                {
                    e.Graphics.DrawPath(lapiz, ruta);
                }
            };
            caja.Enter += delegate { marco.Invalidate(); };
            caja.Leave += delegate { marco.Invalidate(); };
            marco.Click += delegate { caja.Focus(); };
            return marco;
        }

        private static bool ColoresDeEtiqueta(string columna, string valor, out Color fondo, out Color texto)
        {
            fondo = GrisEtiqueta;
            texto = TextoSuave;
            if (columna != "Estado" && columna != "Prioridad" && columna != "Importancia" && columna != "Nivel de Alerta")
            {
                return false;
            }
            switch (valor)
            {
                case "Crítica":
                case "Roja":
                    fondo = Rojo;
                    texto = Color.White;
                    return true;
                case "Alta":
                    fondo = RojoClaro;
                    texto = RojoOscuro;
                    return true;
                case "Media":
                case "Naranja":
                case "Amarilla":
                case "Solicitada":
                    fondo = AmbarClaro;
                    texto = Color.FromArgb(133, 79, 11);
                    return true;
                case "Enviada":
                case "Información":
                    fondo = AzulClaro;
                    texto = Azul;
                    return true;
                case "Baja":
                case "Recibida":
                    fondo = VerdeClaro;
                    texto = Verde;
                    return true;
                case "Rechazada":
                    return true;
                default:
                    return false;
            }
        }

        private static void PintarEtiqueta(DataGridView grilla, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0 || e.Value == null || e.Value == DBNull.Value)
            {
                return;
            }
            string valor = e.Value.ToString();
            Color fondo;
            Color texto;
            if (!ColoresDeEtiqueta(grilla.Columns[e.ColumnIndex].Name, valor, out fondo, out texto))
            {
                return;
            }
            Font fuente = e.CellStyle.Font ?? grilla.Font;
            int ancho = Math.Min(e.CellBounds.Width - 10, TextRenderer.MeasureText(valor, fuente).Width + 16);
            if (ancho < 30)
            {
                return;
            }

            e.Paint(e.CellBounds, DataGridViewPaintParts.Background | DataGridViewPaintParts.SelectionBackground | DataGridViewPaintParts.Border);
            Rectangle pastilla = new Rectangle(e.CellBounds.X + 6, e.CellBounds.Y + (e.CellBounds.Height - 22) / 2, ancho, 22);
            SmoothingMode anterior = e.Graphics.SmoothingMode;
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (GraphicsPath ruta = RutaRedondeada(pastilla, 10))
            using (SolidBrush brocha = new SolidBrush(fondo))
            {
                e.Graphics.FillPath(brocha, ruta);
            }
            e.Graphics.SmoothingMode = anterior;
            TextRenderer.DrawText(e.Graphics, valor, fuente, pastilla, texto,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis);
            e.Handled = true;
        }

        public static Label Titulo(string texto)
        {
            Label etiqueta = new Label();
            etiqueta.Text = texto;
            etiqueta.Font = FuenteTitulo;
            etiqueta.ForeColor = Texto;
            etiqueta.AutoSize = true;
            return etiqueta;
        }

        public static Label Etiqueta(string texto)
        {
            Label etiqueta = new Label();
            etiqueta.Text = texto;
            etiqueta.Font = Fuente;
            etiqueta.ForeColor = Texto;
            etiqueta.AutoSize = false;
            etiqueta.Size = new Size(125, 24);
            etiqueta.TextAlign = ContentAlignment.MiddleLeft;
            return etiqueta;
        }

        public static Label Nota(string texto, int ancho)
        {
            Label etiqueta = new Label();
            etiqueta.Text = texto;
            etiqueta.Font = FuentePequena;
            etiqueta.ForeColor = TextoSuave;
            etiqueta.AutoSize = false;
            etiqueta.Size = new Size(ancho, 22);
            return etiqueta;
        }

        public static TextBox Caja(int ancho)
        {
            TextBox caja = new CajaTexto();
            caja.Width = ancho;
            caja.Font = Fuente;
            caja.ForeColor = Texto;
            caja.BorderStyle = BorderStyle.FixedSingle;
            return caja;
        }

        public static ComboBox Combo(int ancho)
        {
            ComboBox combo = new ComboBox();
            combo.Width = ancho;
            combo.Font = Fuente;
            combo.ForeColor = Texto;
            combo.DropDownStyle = ComboBoxStyle.DropDownList;
            combo.FlatStyle = FlatStyle.Flat;
            return combo;
        }

        public static NumericUpDown Numero(int ancho, int decimales, decimal maximo)
        {
            NumericUpDown numero = new NumericUpDown();
            numero.Width = ancho;
            numero.Font = Fuente;
            numero.DecimalPlaces = decimales;
            numero.Maximum = maximo;
            numero.Minimum = 0;
            numero.ThousandsSeparator = true;
            numero.TextAlign = HorizontalAlignment.Right;
            return numero;
        }

        public static DateTimePicker Fecha(int ancho)
        {
            DateTimePicker fecha = new DateTimePicker();
            fecha.Width = ancho;
            fecha.Font = Fuente;
            fecha.Format = DateTimePickerFormat.Short;
            return fecha;
        }

        public static CheckBox Casilla(string texto)
        {
            CheckBox casilla = new CheckBox();
            casilla.Text = texto;
            casilla.Font = Fuente;
            casilla.ForeColor = Texto;
            casilla.AutoSize = true;
            return casilla;
        }

        public static Panel Tarjeta(string titulo, int x, int y, int ancho, int alto)
        {
            Panel tarjeta = new Panel();
            tarjeta.BackColor = Color.White;
            tarjeta.Location = new Point(x, y);
            tarjeta.Size = new Size(ancho, alto);

            tarjeta.Tag = "tarjeta";
            Redondear(tarjeta, 14);

            Panel marca = new Panel();
            marca.BackColor = Primario;
            marca.Location = new Point(14, 13);
            marca.Size = new Size(5, 20);
            tarjeta.Controls.Add(marca);

            Label etiquetaTitulo = new Label();
            etiquetaTitulo.Text = titulo;
            etiquetaTitulo.Font = FuenteSubtitulo;
            etiquetaTitulo.ForeColor = Texto;
            etiquetaTitulo.AutoSize = true;
            etiquetaTitulo.Location = new Point(24, 11);
            tarjeta.Controls.Add(etiquetaTitulo);

            Panel linea = new Panel();
            linea.BackColor = Borde;
            linea.Location = new Point(14, 40);
            linea.Size = new Size(ancho - 28, 1);
            tarjeta.Controls.Add(linea);

            return tarjeta;
        }

        public static void Fila(Control padre, string etiqueta, Control control, ref int y)
        {
            Label texto = Etiqueta(etiqueta);
            texto.Location = new Point(14, y + 2);
            control.Location = new Point(142, y);
            padre.Controls.Add(texto);
            padre.Controls.Add(control);
            y += 36;
        }

        public static DataGridView Grilla()
        {
            DataGridView grilla = new DataGridView();
            grilla.BackgroundColor = Color.White;
            grilla.BorderStyle = BorderStyle.None;
            grilla.AllowUserToAddRows = false;
            grilla.AllowUserToDeleteRows = false;
            grilla.AllowUserToResizeRows = false;
            grilla.ReadOnly = true;
            grilla.MultiSelect = false;
            grilla.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grilla.RowHeadersVisible = false;
            grilla.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grilla.EnableHeadersVisualStyles = false;
            grilla.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            grilla.ColumnHeadersDefaultCellStyle.BackColor = EncabezadoGrilla;
            grilla.ColumnHeadersDefaultCellStyle.ForeColor = PrimarioOscuro;
            grilla.ColumnHeadersDefaultCellStyle.SelectionBackColor = EncabezadoGrilla;
            grilla.ColumnHeadersDefaultCellStyle.SelectionForeColor = PrimarioOscuro;
            grilla.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 9.5F);
            grilla.ColumnHeadersDefaultCellStyle.Padding = new Padding(8, 0, 8, 0);
            grilla.ColumnHeadersHeight = 42;
            grilla.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            grilla.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F);
            grilla.DefaultCellStyle.ForeColor = Texto;
            grilla.DefaultCellStyle.SelectionBackColor = PrimarioClaro;
            grilla.DefaultCellStyle.SelectionForeColor = Texto;
            grilla.DefaultCellStyle.Padding = new Padding(8, 0, 8, 0);
            grilla.AlternatingRowsDefaultCellStyle.BackColor = FilaAlterna;
            grilla.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grilla.GridColor = Borde;
            grilla.RowTemplate.Height = 36;

            PropertyInfo dobleBufer = typeof(DataGridView).GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic);
            if (dobleBufer != null)
            {
                dobleBufer.SetValue(grilla, true, null);
            }

            grilla.CellPainting += delegate (object sender, DataGridViewCellPaintingEventArgs e)
            {
                PintarEtiqueta(grilla, e);
            };
            int filaEncima = -1;
            grilla.CellMouseEnter += delegate (object sender, DataGridViewCellEventArgs e)
            {
                if (e.RowIndex < 0 || e.RowIndex == filaEncima)
                {
                    return;
                }
                int anterior = filaEncima;
                filaEncima = e.RowIndex;
                if (anterior >= 0 && anterior < grilla.RowCount)
                {
                    grilla.InvalidateRow(anterior);
                }
                if (filaEncima < grilla.RowCount)
                {
                    grilla.InvalidateRow(filaEncima);
                }
            };
            grilla.MouseLeave += delegate
            {
                int anterior = filaEncima;
                filaEncima = -1;
                if (anterior >= 0 && anterior < grilla.RowCount)
                {
                    grilla.InvalidateRow(anterior);
                }
            };
            grilla.CellFormatting += delegate (object sender, DataGridViewCellFormattingEventArgs e)
            {
                if (e.RowIndex >= 0 && e.RowIndex == filaEncima && e.RowIndex < grilla.RowCount && (grilla.Rows.GetRowState(e.RowIndex) & DataGridViewElementStates.Selected) == 0)
                {
                    e.CellStyle.BackColor = GrisEncima;
                }
            };
            grilla.Paint += delegate (object sender, PaintEventArgs e)
            {
                if (grilla.RowCount > 0)
                {
                    return;
                }
                int arriba = grilla.ColumnHeadersVisible && grilla.ColumnCount > 0 ? grilla.ColumnHeadersHeight : 0;
                Rectangle zona = new Rectangle(0, arriba, grilla.ClientSize.Width, grilla.ClientSize.Height - arriba);
                if (zona.Height < 30 || zona.Width < 120)
                {
                    return;
                }
                TextRenderer.DrawText(e.Graphics, "No hay datos para mostrar.", FuentePequena, zona, TextoSuave,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);
            };
            grilla.DataBindingComplete += delegate
            {
                foreach (DataGridViewColumn columna in grilla.Columns)
                {
                    if (columna.ValueType == typeof(DateTime))
                    {
                        columna.DefaultCellStyle.Format = "dd/MM/yyyy";
                    }
                    if (columna.ValueType == typeof(decimal))
                    {
                        columna.DefaultCellStyle.Format = "#,##0.##";
                    }

                    Type tipo = columna.ValueType;
                    bool esCantidad = tipo == typeof(decimal) || tipo == typeof(double)
                        || ((tipo == typeof(int) || tipo == typeof(long) || tipo == typeof(short) || tipo == typeof(byte))
                            && !columna.Name.StartsWith("Id"));
                    if (esCantidad)
                    {
                        columna.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                        columna.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
                    }
                }
            };
            return grilla;
        }

        public static void LlenarCombo(ComboBox combo, DataTable tabla, string columnaValor, string columnaTexto, string opcionVacia)
        {
            if (opcionVacia != null)
            {
                DataRow fila = tabla.NewRow();
                fila[columnaValor] = DBNull.Value;
                fila[columnaTexto] = opcionVacia;
                tabla.Rows.InsertAt(fila, 0);
            }
            combo.DataSource = null;
            combo.DisplayMember = columnaTexto;
            combo.ValueMember = columnaValor;
            combo.DataSource = tabla;
        }

        public static object ValorCombo(ComboBox combo)
        {
            if (combo.SelectedValue == null)
            {
                return DBNull.Value;
            }
            return combo.SelectedValue;
        }

        public static void SoloDigitos(TextBox caja)
        {
            caja.KeyPress += delegate (object sender, KeyPressEventArgs e)
            {
                if (!char.IsControl(e.KeyChar) && (e.KeyChar < '0' || e.KeyChar > '9'))
                {
                    e.Handled = true;
                }
            };
        }

        public static bool TelefonoValido(string texto)
        {
            string telefono = texto == null ? "" : texto.Trim();
            if (telefono == "")
            {
                return true;
            }
            if (telefono.Length != 8)
            {
                return false;
            }
            foreach (char caracter in telefono)
            {
                if (caracter < '0' || caracter > '9')
                {
                    return false;
                }
            }
            return true;
        }

        public static bool CorreoValido(string texto)
        {
            string correo = texto == null ? "" : texto.Trim();
            if (correo == "")
            {
                return true;
            }
            int arroba = correo.IndexOf('@');
            int punto = correo.LastIndexOf('.');
            return arroba > 0 && correo.IndexOf(' ') < 0 && punto > arroba + 1 && punto < correo.Length - 1;
        }

        public static void OcultarColumna(DataGridView grilla, string columna)
        {
            grilla.DataBindingComplete += delegate
            {
                if (grilla.Columns.Contains(columna))
                {
                    grilla.Columns[columna].Visible = false;
                }
            };
            if (grilla.Columns.Contains(columna))
            {
                grilla.Columns[columna].Visible = false;
            }
        }

        public static void AlPresionarEnter(TextBox caja, EventHandler accion)
        {
            caja.KeyDown += delegate (object sender, KeyEventArgs e)
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    accion(sender, EventArgs.Empty);
                }
            };
        }

        public static object ValorFila(DataGridView grilla, string columna)
        {
            if (grilla.CurrentRow == null || !grilla.Columns.Contains(columna))
            {
                return null;
            }
            object valor = grilla.CurrentRow.Cells[columna].Value;
            if (valor == null || valor == DBNull.Value)
            {
                return null;
            }
            return valor;
        }
    }
}
