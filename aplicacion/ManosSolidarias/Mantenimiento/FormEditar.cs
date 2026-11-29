using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace ManosSolidarias
{
    // Ventana para registrar o modificar un registro de cualquier tabla. Se arma sola con los campos de la Entidad.
    //
    // Diseño: encabezado con icono y título, una tarjeta blanca con los datos agrupados por secciones,
    // cajas redondeadas que se marcan en rojo al escribir y los botones abajo a la derecha.
    //
    // Los campos con VisibleSi aparecen o se esconden según lo que se elija en otro campo: por ejemplo,
    // el edificio, el piso y el número de departamento solo salen si la familia vive en "Departamento".
    public class FormEditar : Form
    {
        private const string Marcador = "Seleccione...";
        private const int AnchoTarjeta = 600;
        private const int Margen = 22;
        private const int AnchoTotal = 556;
        private const int AnchoMedio = 270;
        private const int Separacion = 16;
        private const int AltoEncabezado = 78;
        private const int AltoPie = 68;

        private static readonly Font FuenteEtiqueta = new Font("Segoe UI Semibold", 9.5F);
        private static readonly Font FuenteTituloVentana = new Font("Segoe UI Semibold", 14F);

        private readonly Entidad entidad;
        private readonly int? id;
        private readonly int? idPadre;
        private readonly bool creando;

        private readonly List<Campo> campos = new List<Campo>();
        private readonly Dictionary<string, Panel> bloques = new Dictionary<string, Panel>();
        private readonly Dictionary<string, Control> controles = new Dictionary<string, Control>();
        private readonly Dictionary<string, Label> etiquetas = new Dictionary<string, Label>();
        private readonly Dictionary<string, Label> asteriscos = new Dictionary<string, Label>();
        private readonly Dictionary<string, bool> ocultos = new Dictionary<string, bool>();
        // Último valor que el programa puso solo en un campo (para saber si el usuario lo cambió a mano).
        private readonly Dictionary<string, string> rellenados = new Dictionary<string, string>();
        private readonly Panel tarjeta = new Panel();

        // Id del registro recién creado (0 si el procedimiento no lo devuelve).
        public int IdCreado;

        // id = null para registrar; valores = datos actuales del registro al modificar.
        public FormEditar(Entidad entidad, int? id, int? idPadre, Dictionary<string, object> valores)
        {
            this.entidad = entidad;
            this.id = id;
            this.idPadre = idPadre;
            creando = id == null;

            string titulo;
            if (entidad.TituloEditar != null)
            {
                titulo = entidad.TituloEditar;
            }
            else
            {
                titulo = (creando ? "Registrar " : "Modificar ") + entidad.Singular;
            }

            Text = "Manos Solidarias - " + titulo;
            Font = Tema.Fuente;
            ForeColor = Tema.Texto;
            BackColor = Tema.Crema;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;

            Panel encabezado = CrearEncabezado(titulo);

            tarjeta.BackColor = Color.White;
            tarjeta.Location = new Point(20, 16);
            tarjeta.Size = new Size(AnchoTarjeta, 100);
            tarjeta.Tag = "tarjeta";
            Tema.Redondear(tarjeta, 8);

            foreach (Campo c in entidad.Campos)
            {
                if (creando && c.SoloModificar)
                {
                    continue;
                }
                if (!creando && c.SoloCrear)
                {
                    continue;
                }
                campos.Add(c);
                AgregarCampo(c);
            }

            if (valores != null)
            {
                foreach (Campo c in campos)
                {
                    if (valores.ContainsKey(c.Nombre))
                    {
                        Poner(c, valores[c.Nombre]);
                    }
                }
            }
            else
            {
                foreach (Campo c in campos)
                {
                    if (c.ValorInicial != null)
                    {
                        Poner(c, c.ValorInicial);
                    }
                }
            }

            Panel cuerpo = new Panel();
            cuerpo.Dock = DockStyle.Fill;
            cuerpo.AutoScroll = true;
            cuerpo.BackColor = Tema.Crema;
            Tema.Sombras(cuerpo);
            cuerpo.Controls.Add(tarjeta);

            // Espacio debajo de la tarjeta, para que la sombra no quede cortada al desplazarse.
            Panel respiro = new Panel();
            respiro.BackColor = Tema.Crema;
            respiro.Size = new Size(1, 18);
            respiro.Tag = "respiro";
            cuerpo.Controls.Add(respiro);

            Panel pie = CrearPie();

            // El panel que ocupa el resto (Fill) se agrega primero.
            Controls.Add(cuerpo);
            Controls.Add(pie);
            Controls.Add(encabezado);

            ActualizarVisibilidad();

            // El cursor empieza en la primera caja de texto.
            foreach (Campo c in campos)
            {
                if (controles.ContainsKey(c.Nombre) && controles[c.Nombre] is TextBox && !ocultos[c.Nombre])
                {
                    ActiveControl = controles[c.Nombre];
                    break;
                }
            }
        }

        // ---------- Encabezado y pie ----------

        private Panel CrearEncabezado(string titulo)
        {
            Panel encabezado = new Panel();
            encabezado.Dock = DockStyle.Top;
            encabezado.Height = AltoEncabezado;
            encabezado.BackColor = Color.White;

            // Cuadro rojo redondeado con un icono: "+" al registrar, lápiz al modificar.
            string icono = creando ? "" : "";
            Panel insignia = new Panel();
            insignia.Location = new Point(20, 17);
            insignia.Size = new Size(44, 44);
            insignia.Paint += delegate (object sender, PaintEventArgs e)
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (GraphicsPath ruta = Tema.RutaRedondeada(new Rectangle(0, 0, 43, 43), 11))
                using (SolidBrush rojo = new SolidBrush(Tema.Rojo))
                {
                    e.Graphics.FillPath(rojo, ruta);
                }
                TextRenderer.DrawText(e.Graphics, icono, Tema.FuenteIconosGrande, new Rectangle(0, 0, 44, 44), Color.White,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);
            };
            encabezado.Controls.Add(insignia);

            Label lblTitulo = new Label();
            lblTitulo.Text = char.ToUpper(titulo[0]) + titulo.Substring(1);
            lblTitulo.Font = FuenteTituloVentana;
            lblTitulo.ForeColor = Tema.Texto;
            lblTitulo.AutoSize = true;
            lblTitulo.Location = new Point(76, 14);
            encabezado.Controls.Add(lblTitulo);

            Label lblAyuda = new Label();
            lblAyuda.Text = "Los datos marcados con * son obligatorios.";
            lblAyuda.Font = Tema.FuentePequena;
            lblAyuda.ForeColor = Tema.TextoSuave;
            lblAyuda.AutoSize = true;
            lblAyuda.Location = new Point(78, 44);
            encabezado.Controls.Add(lblAyuda);

            Panel linea = new Panel();
            linea.Dock = DockStyle.Bottom;
            linea.Height = 1;
            linea.BackColor = Tema.Borde;
            encabezado.Controls.Add(linea);
            return encabezado;
        }

        private Panel CrearPie()
        {
            Panel pie = new Panel();
            pie.Dock = DockStyle.Bottom;
            pie.Height = AltoPie;
            pie.BackColor = Color.White;

            Panel linea = new Panel();
            linea.Dock = DockStyle.Top;
            linea.Height = 1;
            linea.BackColor = Tema.Borde;
            pie.Controls.Add(linea);

            Button btnGuardar = Tema.BotonPrincipal(creando ? "Guardar" : "Guardar cambios", 190);
            btnGuardar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnGuardar.Location = new Point(pie.Width - 190 - 20, 15);
            btnGuardar.Click += Guardar;
            pie.Controls.Add(btnGuardar);

            Button btnCancelar = Tema.BotonSecundario("Cancelar", 130);
            btnCancelar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnCancelar.Location = new Point(pie.Width - 190 - 20 - 130 - 10, 15);
            btnCancelar.DialogResult = DialogResult.Cancel;
            pie.Controls.Add(btnCancelar);

            CancelButton = btnCancelar;
            return pie;
        }

        // ---------- Campos ----------

        // Los campos cortos (números, fechas, teléfono y los marcados como "Medio") ocupan media fila,
        // para que dos de ellos queden uno al lado del otro.
        private static bool OcupaMedia(Campo c)
        {
            if (c.Tipo == TipoCampo.Seccion || c.Tipo == TipoCampo.Booleano || c.Botones)
            {
                return false;
            }
            if (c.Medio)
            {
                return true;
            }
            bool corto = c.Tipo == TipoCampo.Entero || c.Tipo == TipoCampo.Decimal
                || c.Tipo == TipoCampo.Fecha || c.Tipo == TipoCampo.FechaOpcional;
            return corto && c.Etiqueta.Length <= 34;
        }

        // Marco redondeado alrededor de un control; se pinta de rojo mientras se escribe o se elige en él.
        private static Panel Marco(Control interior, int ancho, int x, int y)
        {
            Panel marco = new Panel();
            marco.BackColor = Color.White;
            marco.Size = new Size(ancho, 40);
            interior.Location = new Point(x, y);
            interior.Width = ancho - x * 2;
            marco.Controls.Add(interior);

            marco.Paint += delegate (object sender, PaintEventArgs e)
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                bool activo = interior.ContainsFocus;
                using (GraphicsPath ruta = Tema.RutaRedondeada(new Rectangle(0, 0, marco.Width - 1, marco.Height - 1), 8))
                using (Pen lapiz = new Pen(activo ? Tema.Rojo : Tema.BordeFuerte, activo ? 1.6F : 1F))
                {
                    e.Graphics.DrawPath(lapiz, ruta);
                }
            };
            interior.Enter += delegate { marco.Invalidate(); };
            interior.Leave += delegate { marco.Invalidate(); };
            marco.Click += delegate { interior.Focus(); };
            return marco;
        }

        private void AgregarCampo(Campo c)
        {
            int ancho = OcupaMedia(c) ? AnchoMedio : AnchoTotal;
            Panel bloque = new Panel();
            bloque.BackColor = Color.White;
            bloque.Width = ancho;
            bloques[c.Nombre] = bloque;
            ocultos[c.Nombre] = false;
            tarjeta.Controls.Add(bloque);

            // Título de sección: marca roja, texto y una línea fina.
            if (c.Tipo == TipoCampo.Seccion)
            {
                Panel marca = new Panel();
                marca.BackColor = Tema.Rojo;
                marca.Location = new Point(0, 9);
                marca.Size = new Size(4, 16);
                bloque.Controls.Add(marca);

                Label seccion = new Label();
                seccion.Text = c.Etiqueta;
                seccion.Font = Tema.FuenteNegrita;
                seccion.ForeColor = Tema.Texto;
                seccion.AutoSize = true;
                seccion.Location = new Point(11, 6);
                bloque.Controls.Add(seccion);

                Panel linea = new Panel();
                linea.BackColor = Tema.Borde;
                linea.Location = new Point(0, 30);
                linea.Size = new Size(ancho, 1);
                bloque.Controls.Add(linea);

                bloque.Height = 42;
                return;
            }

            int y = 0;
            if (c.Tipo != TipoCampo.Booleano)
            {
                Label etiqueta = new Label();
                etiqueta.Text = c.Etiqueta;
                etiqueta.Font = FuenteEtiqueta;
                etiqueta.ForeColor = Tema.Texto;
                etiqueta.AutoSize = true;
                etiqueta.Location = new Point(0, 0);
                bloque.Controls.Add(etiqueta);
                etiquetas[c.Nombre] = etiqueta;

                if (c.Requerido)
                {
                    Label asterisco = new Label();
                    asterisco.Text = "*";
                    asterisco.Font = FuenteEtiqueta;
                    asterisco.ForeColor = Tema.Rojo;
                    asterisco.AutoSize = true;
                    asterisco.Location = new Point(etiqueta.PreferredWidth - 2, 0);
                    bloque.Controls.Add(asterisco);
                    asteriscos[c.Nombre] = asterisco;
                }
                y = etiqueta.PreferredHeight + 5;
            }

            Control valor;
            Control visible;
            switch (c.Tipo)
            {
                case TipoCampo.TextoLargo:
                    {
                        TextBox caja = Tema.Caja(100);
                        caja.MaxLength = c.Largo;
                        Panel marco = Tema.CajaRedondeada(caja, ancho);
                        caja.Multiline = true;
                        caja.ScrollBars = ScrollBars.Vertical;
                        caja.Height = 62;
                        marco.Height = 82;
                        valor = caja;
                        visible = marco;
                        break;
                    }
                case TipoCampo.Clave:
                    {
                        TextBox caja = Tema.Caja(100);
                        caja.UseSystemPasswordChar = true;
                        caja.MaxLength = c.Largo;
                        valor = caja;
                        visible = Tema.CajaRedondeada(caja, ancho);
                        break;
                    }
                case TipoCampo.Entero:
                case TipoCampo.Decimal:
                    {
                        NumericUpDown numero = Tema.Numero(100, c.Tipo == TipoCampo.Decimal ? 2 : 0, c.Maximo);
                        numero.Minimum = c.Minimo;
                        numero.BorderStyle = BorderStyle.None;
                        valor = numero;
                        visible = Marco(numero, ancho, 12, 10);
                        break;
                    }
                case TipoCampo.Fecha:
                case TipoCampo.FechaOpcional:
                    {
                        DateTimePicker fecha = Tema.Fecha(ancho);
                        if (c.Tipo == TipoCampo.FechaOpcional)
                        {
                            fecha.ShowCheckBox = true;
                            fecha.Checked = false;
                        }
                        valor = fecha;
                        visible = fecha;
                        break;
                    }
                case TipoCampo.Booleano:
                    {
                        CheckBox casilla = Tema.Casilla(c.Etiqueta);
                        valor = casilla;
                        visible = casilla;
                        break;
                    }
                case TipoCampo.Lista:
                    {
                        if (c.Botones)
                        {
                            SelectorOpciones selector = new SelectorOpciones(c.Valores, ancho);
                            selector.Cambio += AlCambiarOpcion;
                            valor = selector;
                            visible = selector;
                        }
                        else
                        {
                            ComboBox combo = Tema.Combo(100);
                            combo.Items.Add(Marcador);
                            foreach (string v in c.Valores)
                            {
                                combo.Items.Add(v);
                            }
                            combo.SelectedIndex = 0;
                            combo.SelectedIndexChanged += AlCambiarOpcion;
                            valor = combo;
                            visible = Marco(combo, ancho, 8, 7);
                        }
                        break;
                    }
                case TipoCampo.Combo:
                    {
                        ComboBox combo = Tema.Combo(100);
                        combo.DropDownWidth = 560;
                        combo.Items.Add(new Opcion(null, c.Requerido ? Marcador : "(Ninguno)"));
                        foreach (Opcion o in c.Fuente(idPadre))
                        {
                            combo.Items.Add(o);
                        }
                        combo.SelectedIndex = 0;
                        combo.SelectedIndexChanged += AlCambiarOpcion;
                        valor = combo;
                        visible = Marco(combo, ancho, 8, 7);
                        break;
                    }
                default:
                    {
                        TextBox caja = Tema.Caja(100);
                        caja.MaxLength = c.Largo;
                        if (c.Nombre == "Telefono")
                        {
                            Tema.SoloDigitos(caja);
                        }
                        if (c.Sugerencias != null)
                        {
                            // Sugiere, mientras se escribe, los valores que ya existen en la base de datos.
                            AutoCompleteStringCollection conocidos = new AutoCompleteStringCollection();
                            foreach (string conocido in c.Sugerencias())
                            {
                                conocidos.Add(conocido);
                            }
                            caja.AutoCompleteCustomSource = conocidos;
                            caja.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                            caja.AutoCompleteSource = AutoCompleteSource.CustomSource;
                        }
                        valor = caja;
                        visible = Tema.CajaRedondeada(caja, ancho);
                        break;
                    }
            }

            visible.Location = new Point(0, y);
            if (visible.Parent == null)
            {
                bloque.Controls.Add(visible);
            }
            y += visible.Height;

            // La ayuda de las cajas de texto se muestra dentro de la caja mientras está vacía; la de los demás, debajo.
            TextBox cajaDeTexto = valor as TextBox;
            if (c.Ayuda != null && cajaDeTexto != null)
            {
                cajaDeTexto.PlaceholderText = c.Ayuda;
            }
            else if (c.Ayuda != null)
            {
                Label nota = Tema.Nota(c.Ayuda, ancho);
                nota.Location = new Point(0, y + 4);
                bloque.Controls.Add(nota);
                y += 24;
            }

            bloque.Height = y + 12;
            controles[c.Nombre] = valor;
        }

        // Coloca los bloques uno debajo de otro; dos campos cortos seguidos comparten la fila.
        private void Acomodar()
        {
            int y = 18;
            int yFila = 0;
            int altoFila = 0;
            bool mitadLibre = false;

            tarjeta.SuspendLayout();
            foreach (Campo c in campos)
            {
                Panel bloque = bloques[c.Nombre];
                if (ocultos[c.Nombre])
                {
                    bloque.Visible = false;
                    continue;
                }
                bloque.Visible = true;

                if (OcupaMedia(c))
                {
                    if (mitadLibre)
                    {
                        bloque.Location = new Point(Margen + AnchoMedio + Separacion, yFila);
                        y = yFila + Math.Max(altoFila, bloque.Height);
                        mitadLibre = false;
                    }
                    else
                    {
                        yFila = y;
                        altoFila = bloque.Height;
                        bloque.Location = new Point(Margen, y);
                        y += bloque.Height;
                        mitadLibre = true;
                    }
                }
                else
                {
                    mitadLibre = false;
                    bloque.Location = new Point(Margen, y);
                    y += bloque.Height;
                }
            }
            tarjeta.Height = y + 6;
            tarjeta.ResumeLayout();

            foreach (Control hermano in tarjeta.Parent == null ? new Control[0] : ControlesDe(tarjeta.Parent))
            {
                if ("respiro".Equals(hermano.Tag))
                {
                    hermano.Location = new Point(0, tarjeta.Bottom);
                }
            }

            // La ventana crece o se achica según los campos que estén a la vista (con tope en el alto de la pantalla).
            int alto = AltoEncabezado + 16 + tarjeta.Height + 20 + AltoPie;
            int tope = Screen.PrimaryScreen.WorkingArea.Height - 90;
            int anchoVentana = AnchoTarjeta + 40;
            if (alto > tope)
            {
                alto = tope;
                anchoVentana += SystemInformation.VerticalScrollBarWidth;
            }
            ClientSize = new Size(anchoVentana, alto);
            if (tarjeta.Parent != null)
            {
                tarjeta.Parent.Invalidate();
            }
        }

        private static Control[] ControlesDe(Control padre)
        {
            Control[] lista = new Control[padre.Controls.Count];
            padre.Controls.CopyTo(lista, 0);
            return lista;
        }

        // ---------- Poner y leer valores ----------

        private void Poner(Campo c, object valor)
        {
            if (c.Tipo == TipoCampo.Seccion || valor == null || valor == DBNull.Value)
            {
                return;
            }
            Control k = controles[c.Nombre];
            switch (c.Tipo)
            {
                case TipoCampo.Entero:
                case TipoCampo.Decimal:
                    {
                        NumericUpDown n = (NumericUpDown)k;
                        decimal d = Convert.ToDecimal(valor);
                        if (d < n.Minimum)
                        {
                            d = n.Minimum;
                        }
                        if (d > n.Maximum)
                        {
                            d = n.Maximum;
                        }
                        n.Value = d;
                        break;
                    }
                case TipoCampo.Fecha:
                case TipoCampo.FechaOpcional:
                    {
                        DateTimePicker p = (DateTimePicker)k;
                        p.Value = Convert.ToDateTime(valor);
                        if (c.Tipo == TipoCampo.FechaOpcional)
                        {
                            p.Checked = true;
                        }
                        break;
                    }
                case TipoCampo.Booleano:
                    ((CheckBox)k).Checked = Convert.ToBoolean(valor);
                    break;
                case TipoCampo.Lista:
                    {
                        string texto = Convert.ToString(valor).Trim();
                        SelectorOpciones selector = k as SelectorOpciones;
                        if (selector != null)
                        {
                            if (Array.IndexOf(c.Valores, texto) >= 0)
                            {
                                selector.Valor = texto;
                            }
                            break;
                        }
                        ComboBox cb = (ComboBox)k;
                        for (int i = 1; i < cb.Items.Count; i++)
                        {
                            if (Convert.ToString(cb.Items[i]) == texto)
                            {
                                cb.SelectedIndex = i;
                                break;
                            }
                        }
                        break;
                    }
                case TipoCampo.Combo:
                    {
                        ComboBox cb = (ComboBox)k;
                        string texto = Convert.ToString(valor).Trim();
                        for (int i = 0; i < cb.Items.Count; i++)
                        {
                            Opcion o = (Opcion)cb.Items[i];
                            if (o.Valor != null && Convert.ToString(o.Valor).Trim() == texto)
                            {
                                cb.SelectedIndex = i;
                                break;
                            }
                        }
                        break;
                    }
                default:
                    ((TextBox)k).Text = Convert.ToString(valor);
                    break;
            }
        }

        private object Leer(Campo c)
        {
            if (c.Tipo == TipoCampo.Seccion || ocultos[c.Nombre])
            {
                return null;
            }
            Control k = controles[c.Nombre];
            switch (c.Tipo)
            {
                case TipoCampo.Clave:
                    {
                        string s = ((TextBox)k).Text;
                        return s.Length == 0 ? null : s;
                    }
                case TipoCampo.Entero:
                    return (int)((NumericUpDown)k).Value;
                case TipoCampo.Decimal:
                    return ((NumericUpDown)k).Value;
                case TipoCampo.Fecha:
                    return ((DateTimePicker)k).Value.Date;
                case TipoCampo.FechaOpcional:
                    {
                        DateTimePicker p = (DateTimePicker)k;
                        if (p.Checked)
                        {
                            return p.Value.Date;
                        }
                        return null;
                    }
                case TipoCampo.Booleano:
                    return ((CheckBox)k).Checked;
                case TipoCampo.Lista:
                    {
                        SelectorOpciones selector = k as SelectorOpciones;
                        if (selector != null)
                        {
                            return selector.Valor;
                        }
                        ComboBox cb = (ComboBox)k;
                        if (cb.SelectedIndex <= 0)
                        {
                            return null;
                        }
                        return Convert.ToString(cb.SelectedItem);
                    }
                case TipoCampo.Combo:
                    {
                        Opcion o = ((ComboBox)k).SelectedItem as Opcion;
                        return o == null ? null : o.Valor;
                    }
                default:
                    {
                        string s = ((TextBox)k).Text.Trim();
                        return s.Length == 0 ? null : s;
                    }
            }
        }

        // ---------- Campos que aparecen o se esconden según otra opción ----------

        private void AlCambiarOpcion(object sender, EventArgs e)
        {
            RellenarDesde(sender);
            ActualizarVisibilidad();
        }

        // Si el combo que cambió está configurado para rellenar otro campo (la comunidad rellena la zona),
        // copia el dato, pero solo si ese campo está vacío o todavía tiene lo que el programa puso antes.
        private void RellenarDesde(object origen)
        {
            ComboBox combo = origen as ComboBox;
            if (combo == null)
            {
                return;
            }
            foreach (Campo c in campos)
            {
                if (c.RellenaCampo == null || !controles.ContainsKey(c.Nombre) || controles[c.Nombre] != combo
                    || !controles.ContainsKey(c.RellenaCampo))
                {
                    continue;
                }
                Opcion elegida = combo.SelectedItem as Opcion;
                TextBox destino = controles[c.RellenaCampo] as TextBox;
                if (elegida == null || elegida.Dato == null || destino == null)
                {
                    return;
                }
                string anterior = rellenados.ContainsKey(c.RellenaCampo) ? rellenados[c.RellenaCampo] : "";
                if (destino.Text.Trim() == "" || destino.Text == anterior)
                {
                    destino.Text = elegida.Dato;
                    rellenados[c.RellenaCampo] = elegida.Dato;
                }
                return;
            }
        }

        private string TextoDe(string nombreCampo)
        {
            foreach (Campo c in campos)
            {
                if (c.Nombre == nombreCampo)
                {
                    object v = Leer(c);
                    return v == null ? "" : Convert.ToString(v);
                }
            }
            return "";
        }

        private void ActualizarVisibilidad()
        {
            foreach (Campo c in campos)
            {
                if (c.VisibleSiCampo != null)
                {
                    ocultos[c.Nombre] = Array.IndexOf(c.VisibleSiValores, TextoDe(c.VisibleSiCampo)) < 0;
                }
                if (c.EtiquetaSiCampo != null && etiquetas.ContainsKey(c.Nombre))
                {
                    bool alterna = TextoDe(c.EtiquetaSiCampo) == c.EtiquetaSiValor;
                    Label etiqueta = etiquetas[c.Nombre];
                    etiqueta.Text = alterna ? c.EtiquetaAlterna : c.Etiqueta;
                    if (asteriscos.ContainsKey(c.Nombre))
                    {
                        asteriscos[c.Nombre].Left = etiqueta.PreferredWidth - 2;
                    }
                }
            }
            Acomodar();
        }

        // ---------- Guardar ----------

        private void Guardar(object sender, EventArgs e)
        {
            Dictionary<string, object> valores = new Dictionary<string, object>();
            foreach (Campo c in campos)
            {
                if (c.Tipo == TipoCampo.Seccion)
                {
                    continue;
                }

                object v = Leer(c);
                string nombre = etiquetas.ContainsKey(c.Nombre) ? etiquetas[c.Nombre].Text : c.Etiqueta;
                if (c.Requerido && !ocultos[c.Nombre] && v == null)
                {
                    Mensaje.Aviso("Falta completar: " + nombre);
                    controles[c.Nombre].Focus();
                    return;
                }
                if (c.Nombre == "Telefono" && !Tema.TelefonoValido(Convert.ToString(v)))
                {
                    Mensaje.Aviso("El teléfono debe tener 8 dígitos (solo números), o quedar vacío.");
                    controles[c.Nombre].Focus();
                    return;
                }
                if (c.Nombre == "Correo" && !Tema.CorreoValido(Convert.ToString(v)))
                {
                    Mensaje.Aviso("El correo electrónico no tiene un formato válido.");
                    controles[c.Nombre].Focus();
                    return;
                }
                valores[c.Nombre] = v;
            }

            try
            {
                if (creando && entidad.RegistrarEspecial != null)
                {
                    entidad.RegistrarEspecial(valores, idPadre);
                }
                else
                {
                    List<SqlParameter> ps = new List<SqlParameter>();
                    if (!creando)
                    {
                        ps.Add(BaseDatos.P(entidad.ParamId, id.Value));
                    }
                    else if (entidad.ParamPadre != null)
                    {
                        ps.Add(BaseDatos.P(entidad.ParamPadre, idPadre.Value));
                    }
                    foreach (Campo c in campos)
                    {
                        if (c.SeEnvia && c.Tipo != TipoCampo.Seccion)
                        {
                            ps.Add(BaseDatos.P("@" + c.Nombre, valores[c.Nombre]));
                        }
                    }
                    string usuario = creando ? entidad.UsuarioRegistrar : entidad.UsuarioModificar;
                    if (usuario != null)
                    {
                        ps.Add(BaseDatos.P(usuario, Sesion.IdUsuario));
                    }

                    DataTable resultado = BaseDatos.EjecutarConResultado(creando ? entidad.SpRegistrar : entidad.SpModificar, ps.ToArray());
                    if (creando && resultado.Rows.Count > 0 && resultado.Columns.Count > 0)
                    {
                        object nuevo = resultado.Rows[0][0];
                        if (nuevo is decimal || nuevo is int)
                        {
                            IdCreado = Convert.ToInt32(nuevo);
                        }
                    }
                }

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                Mensaje.Error(ex);
            }
        }
    }
}
