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
        // Paleta: el rojo de Cáritas se reserva para lo importante (acción principal, alertas, módulo activo);
        // el resto usa neutros cálidos para que las pantallas se lean con calma.
        // ---- Paleta: blanco y rojo como base; azul, turquesa, morado, verde y ámbar como acentos ----
        public static readonly Color Rojo = Color.FromArgb(206, 17, 48);
        public static readonly Color RojoOscuro = Color.FromArgb(168, 12, 38);
        public static readonly Color RojoPresionado = Color.FromArgb(138, 10, 32);
        public static readonly Color RojoVivo = Color.FromArgb(232, 44, 74);
        public static readonly Color RojoClaro = Color.FromArgb(253, 232, 236);
        public static readonly Color RojoMuyClaro = Color.FromArgb(255, 245, 246);
        // "Crema" es el fondo general de las pantallas: ahora es un blanco apenas grisáceo, para que las tarjetas blancas resalten.
        public static readonly Color Crema = Color.FromArgb(246, 247, 250);
        public static readonly Color Texto = Color.FromArgb(30, 34, 42);
        public static readonly Color TextoSuave = Color.FromArgb(104, 112, 124);
        public static readonly Color Borde = Color.FromArgb(228, 231, 237);
        public static readonly Color BordeFuerte = Color.FromArgb(202, 208, 218);
        public static readonly Color GrisEncima = Color.FromArgb(241, 243, 247);
        public static readonly Color FilaAlterna = Color.FromArgb(250, 251, 253);
        public static readonly Color EncabezadoGrilla = Color.FromArgb(253, 240, 242);
        public static readonly Color Verde = Color.FromArgb(22, 139, 84);
        public static readonly Color VerdeClaro = Color.FromArgb(226, 246, 236);
        public static readonly Color Ambar = Color.FromArgb(217, 130, 0);
        public static readonly Color AmbarClaro = Color.FromArgb(255, 243, 205);
        // Menú lateral rojo con degradado de arriba hacia abajo.
        public static readonly Color Menu = Color.FromArgb(176, 14, 40);
        public static readonly Color MenuArriba = Color.FromArgb(212, 22, 54);
        public static readonly Color MenuAbajo = Color.FromArgb(122, 8, 30);
        public static readonly Color MenuEncima = Color.FromArgb(226, 62, 90);
        public static readonly Color MenuTextoSuave = Color.FromArgb(255, 226, 231);
        public static readonly Color Vino = Color.FromArgb(118, 8, 30);
        public static readonly Color Azul = Color.FromArgb(29, 99, 196);
        public static readonly Color AzulClaro = Color.FromArgb(227, 238, 253);
        public static readonly Color Turquesa = Color.FromArgb(14, 137, 144);
        public static readonly Color TurquesaClaro = Color.FromArgb(222, 245, 245);
        public static readonly Color Morado = Color.FromArgb(111, 66, 193);
        public static readonly Color MoradoClaro = Color.FromArgb(238, 232, 252);
        public static readonly Color GrisEtiqueta = Color.FromArgb(235, 238, 243);

        public static readonly Font Fuente = new Font("Segoe UI", 10F);
        public static readonly Font FuenteNegrita = new Font("Segoe UI Semibold", 10F);
        public static readonly Font FuenteTitulo = new Font("Segoe UI Semibold", 18F);
        public static readonly Font FuenteSubtitulo = new Font("Segoe UI Semibold", 11.5F);
        public static readonly Font FuentePequena = new Font("Segoe UI", 9F);
        // Iconos de Windows 10 y 11. Si la fuente no existe, Windows usa otra y el sistema sigue funcionando.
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

        // Color sobre el que está apoyado un control (para pintar las esquinas redondeadas).
        public static Color FondoDe(Control control)
        {
            Color fondo = control.Parent == null ? Crema : control.Parent.BackColor;
            return fondo.A < 255 ? Color.White : fondo;
        }

        public static GraphicsPath RutaRedondeada(Rectangle marco, int radio)
        {
            int diametro = radio * 2;
            GraphicsPath ruta = new GraphicsPath();
            ruta.AddArc(marco.X, marco.Y, diametro, diametro, 180, 90);
            ruta.AddArc(marco.Right - diametro, marco.Y, diametro, diametro, 270, 90);
            ruta.AddArc(marco.Right - diametro, marco.Bottom - diametro, diametro, diametro, 0, 90);
            ruta.AddArc(marco.X, marco.Bottom - diametro, diametro, diametro, 90, 90);
            ruta.CloseFigure();
            return ruta;
        }

        // Da a un panel esquinas redondeadas (recortando su forma) y un borde fino.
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
                    panel.Region = new Region(forma);
                }
            };
            panel.SizeChanged += recortar;
            recortar(panel, EventArgs.Empty);

            panel.Paint += delegate (object sender, PaintEventArgs e)
            {
                Rectangle marco = new Rectangle(0, 0, panel.Width - 1, panel.Height - 1);
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (GraphicsPath ruta = RutaRedondeada(marco, radio))
                using (Pen lapiz = new Pen(Borde))
                {
                    e.Graphics.DrawPath(lapiz, ruta);
                }
            };
        }

        // Dibuja una sombra suave debajo de cada tarjeta (control con Tag "tarjeta") del contenedor.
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
                        using (SolidBrush brocha = new SolidBrush(Color.FromArgb(7, 40, 46, 70)))
                        {
                            e.Graphics.FillPath(brocha, ruta);
                        }
                    }
                }
            };
        }

        // Caja de texto dentro de un marco redondeado que se pinta de rojo al escribir en ella.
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
                using (Pen lapiz = new Pen(caja.Focused ? Rojo : BordeFuerte, caja.Focused ? 1.6F : 1F))
                {
                    e.Graphics.DrawPath(lapiz, ruta);
                }
            };
            caja.Enter += delegate { marco.Invalidate(); };
            caja.Leave += delegate { marco.Invalidate(); };
            marco.Click += delegate { caja.Focus(); };
            return marco;
        }

        // Colores de las etiquetas (pastillas) con que las grillas muestran estados, prioridades y alertas.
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
            Redondear(tarjeta, 12);

            // Marca roja corta junto al título: identifica la tarjeta sin teñir todo de rojo.
            Panel marca = new Panel();
            marca.BackColor = Rojo;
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
            grilla.ColumnHeadersDefaultCellStyle.ForeColor = RojoOscuro;
            grilla.ColumnHeadersDefaultCellStyle.SelectionBackColor = EncabezadoGrilla;
            grilla.ColumnHeadersDefaultCellStyle.SelectionForeColor = RojoOscuro;
            grilla.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 9.5F);
            grilla.ColumnHeadersDefaultCellStyle.Padding = new Padding(4, 0, 4, 0);
            grilla.ColumnHeadersHeight = 38;
            grilla.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            grilla.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F);
            grilla.DefaultCellStyle.ForeColor = Texto;
            grilla.DefaultCellStyle.SelectionBackColor = RojoClaro;
            grilla.DefaultCellStyle.SelectionForeColor = Texto;
            grilla.DefaultCellStyle.Padding = new Padding(4, 0, 4, 0);
            grilla.AlternatingRowsDefaultCellStyle.BackColor = FilaAlterna;
            grilla.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grilla.GridColor = Borde;
            grilla.RowTemplate.Height = 32;

            // Evita el parpadeo al desplazarse por listas largas.
            PropertyInfo dobleBufer = typeof(DataGridView).GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic);
            if (dobleBufer != null)
            {
                dobleBufer.SetValue(grilla, true, null);
            }

            grilla.CellPainting += delegate (object sender, DataGridViewCellPaintingEventArgs e)
            {
                PintarEtiqueta(grilla, e);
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

        // Solo deja escribir números (teléfonos).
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

        // Un teléfono es válido si está vacío o si tiene exactamente 8 dígitos.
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

        // Oculta una columna de uso interno (por ejemplo un Id) cada vez que la grilla recibe datos.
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

        // Enter en una caja de texto ejecuta la acción (sin el sonido de aviso de Windows).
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
