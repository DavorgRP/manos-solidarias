using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ManosSolidarias
{
    public class FormInicio : FormBase
    {
        private class Indicador
        {
            public Panel Franja;
            public Panel Circulo;
            public Label Numero;
            public Color ColorAlerta;
            public Color ColorActual;
            public string Icono;
        }

        private readonly Action<string, string> irAModulo;
        private FlowLayoutPanel panelTarjetas;
        private Panel graficoStock;
        private string[] categoriasGrafico = new string[0];
        private int[] alDiaGrafico = new int[0];
        private int[] totalesGrafico = new int[0];
        private Label lblActualizado;
        private Indicador indFamilias;
        private Indicador indVencidos;
        private Indicador indEmergencias;
        private Indicador indPorVencer;
        private Indicador indStockBajo;
        private Indicador indSolicitudes;

        public FormInicio(Action<string, string> irAModulo) : base("Inicio")
        {
            this.irAModulo = irAModulo;
            lblTitulo.Visible = false;
            acentoTitulo.Visible = false;

            Panel banner = new Panel();
            banner.Tag = "tarjeta";
            banner.Location = new Point(20, 12);
            banner.Size = new Size(924, 112);
            Tema.Redondear(banner, 12);
            banner.Paint += PintarBanner;
            Controls.Add(banner);

            panelTarjetas = new FlowLayoutPanel();
            panelTarjetas.Location = new Point(14, 151);
            panelTarjetas.Size = new Size(960, 248);
            panelTarjetas.BackColor = Tema.Crema;
            Tema.Sombras(panelTarjetas);
            Controls.Add(panelTarjetas);
            Label resumen = Tema.Titulo("Resumen operativo");
            resumen.Font = Tema.FuenteSubtitulo;
            resumen.Location = new Point(20, 128);
            Controls.Add(resumen);

            Panel consejos = Tema.Tarjeta("Recuerde", 20, 410, 452, 172);
            Controls.Add(consejos);

            Panel abastecimiento = Tema.Tarjeta("Abastecimiento por categoría", 492, 410, 452, 172);
            Controls.Add(abastecimiento);

            graficoStock = new Panel();
            graficoStock.BackColor = Color.White;
            graficoStock.Location = new Point(16, 50);
            graficoStock.Size = new Size(420, 112);
            graficoStock.Paint += PintarGrafico;
            abastecimiento.Controls.Add(graficoStock);
            if (irAModulo != null)
            {
                EventHandler verStock = delegate { irAModulo("Inventario", "Stock"); };
                abastecimiento.Cursor = Cursors.Hand;
                graficoStock.Cursor = Cursors.Hand;
                abastecimiento.Click += verStock;
                graficoStock.Click += verStock;
            }

            string[] lineas =
            {
                "Las entregas usan primero el lote que vence antes.",
                "Una familia no recibe ayuda dos veces en 7 días.",
                "¿Falta un producto? Pídalo en Transferencias.",
                "Lo vencido no se entrega: se da de baja."
            };
            Color[] colores = { Tema.Primario, Tema.Ambar, Tema.Azul, Tema.Turquesa };
            int numero = 0;
            int y = 54;
            foreach (string linea in lineas)
            {
                Panel punto = new Panel();
                punto.BackColor = colores[numero % colores.Length];
                punto.Location = new Point(19, y + 7);
                punto.Size = new Size(8, 8);
                consejos.Controls.Add(punto);
                numero++;

                Label texto = Tema.Nota(linea, 400);
                texto.Font = Tema.Fuente;
                texto.ForeColor = Tema.Texto;
                texto.Location = new Point(36, y);
                consejos.Controls.Add(texto);
                y += 28;
            }

            lblActualizado = Tema.Nota("", 500);
            lblActualizado.Location = new Point(20, 603);
            Controls.Add(lblActualizado);

            Button btnActualizar = Tema.BotonSecundario("Actualizar", 120);
            btnActualizar.Height = 30;
            btnActualizar.Font = Tema.FuentePequena;
            btnActualizar.Location = new Point(824, 597);
            btnActualizar.Click += delegate { CargarIndicadores(); };
            Controls.Add(btnActualizar);

            indFamilias = AgregarTarjeta("Familias por atender en " + Sesion.Departamento, Tema.Primario, "Familias", "PorAtender", "\uE716");
            indVencidos = AgregarTarjeta("Lotes vencidos por dar de baja", Tema.Rojo, "Inventario", "Vencidos", "\uE74D");
            indEmergencias = AgregarTarjeta("Emergencias activas en " + Sesion.Departamento, Tema.Rojo,
                Sesion.EsSupervisorOSuperior ? "Administración" : null, "Emergencias", "\uE7BA");
            indPorVencer = AgregarTarjeta("Lotes que vencen en 30 días", Tema.Ambar, "Inventario", "PorVencer", "\uE823");
            indStockBajo = AgregarTarjeta("Artículos con stock bajo", Tema.Ambar, "Inventario", "Stock", "\uE7B8");
            indSolicitudes = AgregarTarjeta("Solicitudes de otras sucursales por responder", Tema.Azul, "Transferencias", "PorResponder", "\uE8AB");

            Load += delegate { CargarIndicadores(); };

            TerminarDiseno();
        }

        private void PintarBanner(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Rectangle zona = ((Control)sender).ClientRectangle;
            if (zona.Width < 2 || zona.Height < 2) return;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (LinearGradientBrush fondo = new LinearGradientBrush(zona, Tema.MenuAbajo, Tema.Primario, 0F))
                g.FillRectangle(fondo, zona);
            using (Pen anillo = new Pen(Color.FromArgb(35, 255, 255, 255), 2))
            {
                for (int i = 0; i < 4; i++) g.DrawEllipse(anillo, zona.Width - 240 + i * 23, -74 + i * 11, 260 - i * 46, 260 - i * 46);
            }
            IdentidadVisual.Corazon(g, new Rectangle(zona.Width - 137, 21, 70, 70), Tema.Dorado);
            using (Font mini = new Font("Segoe UI Semibold", 8F))
            using (Font saludo = new Font("Segoe UI Semibold", 21F))
            {
                TextRenderer.DrawText(g, "MANOS SOLIDARIAS  /  CENTRO DE OPERACIONES", mini, new Point(24, 13), Tema.Salvia);
                TextRenderer.DrawText(g, "Bienvenido(a), " + Sesion.NombreCompleto, saludo, new Rectangle(22, 32, zona.Width - 220, 40), Color.White, TextFormatFlags.EndEllipsis | TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter);
                TextRenderer.DrawText(g, Sesion.Sucursal + "  ·  " + Sesion.Departamento + "  ·  " + Sesion.Rol, Tema.Fuente, new Rectangle(24, 77, zona.Width - 220, 24), Tema.MenuTextoSuave, TextFormatFlags.EndEllipsis | TextFormatFlags.SingleLine);
            }
        }

        private bool cargandoIndicadores;

        private async void CargarIndicadores()
        {
            if (cargandoIndicadores)
            {
                return;
            }
            cargandoIndicadores = true;
            try
            {
                int familias = 0;
                int porVencer = 0;
                int vencidos = 0;
                int stockBajo = 0;
                int emergencias = 0;
                int solicitudes = 0;
                DataTable stock = null;
                string miSucursal = Sesion.Sucursal;

                await Task.Run(() =>
                {
                    familias = BaseDatos.Consultar("sp_FamiliasPorAtender", BaseDatos.Entero("@IdDepartamento", Sesion.IdDepartamento)).Rows.Count;
                    porVencer = BaseDatos.Consultar("sp_ProductosPorVencer", BaseDatos.Entero("@IdSucursal", Sesion.IdSucursal), BaseDatos.Entero("@Dias", 30)).Rows.Count;
                    vencidos = BaseDatos.Consultar("sp_ProductosVencidos", BaseDatos.Entero("@IdSucursal", Sesion.IdSucursal)).Rows.Count;
                    stockBajo = BaseDatos.Consultar("sp_ArticulosStockBajo", BaseDatos.Entero("@IdSucursal", Sesion.IdSucursal)).Rows.Count;
                    emergencias = BaseDatos.Consultar("sp_EmergenciasActivas", BaseDatos.Entero("@IdDepartamento", Sesion.IdDepartamento)).Rows.Count;

                    DataTable transferencias = BaseDatos.Consultar("sp_TransferenciasSucursal", BaseDatos.Entero("@IdSucursal", Sesion.IdSucursal));
                    foreach (DataRow fila in transferencias.Rows)
                    {
                        if (fila["Estado"].ToString() == "Solicitada" && fila["Sucursal de Origen"].ToString() == miSucursal)
                        {
                            solicitudes++;
                        }
                    }

                    stock = BaseDatos.Consultar("sp_StockSucursal", BaseDatos.Entero("@IdSucursal", Sesion.IdSucursal));
                });

                if (IsDisposed || Disposing)
                {
                    return;
                }

                PrepararGrafico(stock);
                Mostrar(indFamilias, familias);
                Mostrar(indVencidos, vencidos);
                Mostrar(indEmergencias, emergencias);
                Mostrar(indPorVencer, porVencer);
                Mostrar(indStockBajo, stockBajo);
                Mostrar(indSolicitudes, solicitudes);
                lblActualizado.Text = "Actualizado a las " + DateTime.Now.ToString("HH:mm") + ". Haga clic en una tarjeta para ir directamente a la tarea.";
            }
            catch (Exception ex)
            {
                if (!IsDisposed && !Disposing && Sesion.IdUsuario != 0)
                {
                    Mensaje.Error(ex);
                }
            }
            finally
            {
                cargandoIndicadores = false;
            }
        }

        private void PrepararGrafico(DataTable stock)
        {
            List<string> nombres = new List<string>();
            List<int> alDia = new List<int>();
            List<int> totales = new List<int>();
            foreach (DataRow fila in stock.Rows)
            {
                string categoria = fila["Categoría"].ToString();
                int posicion = nombres.IndexOf(categoria);
                if (posicion < 0)
                {
                    nombres.Add(categoria);
                    alDia.Add(0);
                    totales.Add(0);
                    posicion = nombres.Count - 1;
                }
                totales[posicion]++;
                if (Convert.ToDecimal(fila["Stock Disponible"]) >= Convert.ToDecimal(fila["Stock Mínimo"]))
                {
                    alDia[posicion]++;
                }
            }

            int[] orden = new int[nombres.Count];
            for (int i = 0; i < orden.Length; i++)
            {
                orden[i] = i;
            }
            Array.Sort(orden, delegate (int a, int b)
            {
                int comparacion = (alDia[a] * totales[b]).CompareTo(alDia[b] * totales[a]);
                return comparacion != 0 ? comparacion : string.Compare(nombres[a], nombres[b], StringComparison.CurrentCulture);
            });

            int cuantas = Math.Min(4, orden.Length);
            categoriasGrafico = new string[cuantas];
            alDiaGrafico = new int[cuantas];
            totalesGrafico = new int[cuantas];
            for (int i = 0; i < cuantas; i++)
            {
                categoriasGrafico[i] = nombres[orden[i]];
                alDiaGrafico[i] = alDia[orden[i]];
                totalesGrafico[i] = totales[orden[i]];
            }
            graficoStock.Invalidate();
        }

        private void PintarGrafico(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            int ancho = graficoStock.Width;
            int alto = graficoStock.Height;
            if (categoriasGrafico.Length == 0)
            {
                TextRenderer.DrawText(g, "Todavía no hay artículos en el inventario.", Tema.FuentePequena,
                    new Rectangle(0, 0, ancho, alto), Tema.TextoSuave,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);
                return;
            }

            g.SmoothingMode = SmoothingMode.AntiAlias;
            int altoFila = alto / 4;
            int anchoNombre = ancho * 34 / 100;
            int anchoValor = ancho * 24 / 100;
            int xBarra = anchoNombre + 6;
            int anchoBarra = ancho - anchoNombre - anchoValor - 12;
            int altoBarra = Math.Max(6, altoFila * 36 / 100);

            for (int i = 0; i < categoriasGrafico.Length; i++)
            {
                int y = i * altoFila;
                int yBarra = y + (altoFila - altoBarra) / 2;
                double parte = totalesGrafico[i] == 0 ? 0 : (double)alDiaGrafico[i] / totalesGrafico[i];
                Color color = parte >= 1 ? Tema.Verde : (parte >= 0.5 ? Tema.Ambar : Tema.Rojo);

                TextRenderer.DrawText(g, categoriasGrafico[i], Tema.FuentePequena, new Rectangle(0, y, anchoNombre, altoFila), Tema.Texto,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis);

                using (GraphicsPath fondo = Tema.RutaRedondeada(new Rectangle(xBarra, yBarra, anchoBarra, altoBarra), altoBarra / 2))
                using (SolidBrush gris = new SolidBrush(Tema.Borde))
                {
                    g.FillPath(gris, fondo);
                }

                int anchoLleno = (int)Math.Round(anchoBarra * parte);
                if (anchoLleno > 0)
                {
                    anchoLleno = Math.Max(anchoLleno, altoBarra);
                    using (GraphicsPath lleno = Tema.RutaRedondeada(new Rectangle(xBarra, yBarra, anchoLleno, altoBarra), altoBarra / 2))
                    using (SolidBrush brocha = new SolidBrush(color))
                    {
                        g.FillPath(brocha, lleno);
                    }
                }

                TextRenderer.DrawText(g, alDiaGrafico[i] + " de " + totalesGrafico[i] + " al día", Tema.FuentePequena,
                    new Rectangle(ancho - anchoValor, y, anchoValor, altoFila), color,
                    TextFormatFlags.Right | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);
            }
        }

        private static void Mostrar(Indicador indicador, int valor)
        {
            Color color = valor == 0 ? Tema.Verde : indicador.ColorAlerta;
            indicador.ColorActual = color;
            indicador.Numero.Text = valor.ToString();
            indicador.Numero.ForeColor = Tema.Texto;
            indicador.Franja.BackColor = color;
            indicador.Circulo.Invalidate();
        }

        private Indicador AgregarTarjeta(string texto, Color color, string modulo, string tarea, string icono)
        {
            Indicador indicador = new Indicador();
            indicador.ColorAlerta = color;
            indicador.ColorActual = Tema.BordeFuerte;
            indicador.Icono = icono;

            Panel tarjeta = new Panel();
            tarjeta.Tag = "tarjeta";
            tarjeta.BackColor = Color.White;
            tarjeta.Size = new Size(300, 112);
            tarjeta.Margin = new Padding(6);
            Tema.Redondear(tarjeta, 15);

            Panel franja = new Panel();
            franja.BackColor = Tema.BordeFuerte;
            franja.Location = new Point(0, 16);
            franja.Size = new Size(4, 80);
            tarjeta.Controls.Add(franja);

            Label lblNumero = new Label();
            lblNumero.Text = "…";
            lblNumero.Font = new Font("Segoe UI Semibold", 28F);
            lblNumero.ForeColor = Tema.BordeFuerte;
            lblNumero.AutoSize = true;
            lblNumero.Location = new Point(20, 12);
            tarjeta.Controls.Add(lblNumero);

            Panel circulo = new Panel();
            circulo.BackColor = Color.White;
            circulo.Location = new Point(236, 18);
            circulo.Size = new Size(46, 46);
            circulo.Paint += delegate (object sender, PaintEventArgs e)
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (SolidBrush tinte = new SolidBrush(Color.FromArgb(34, indicador.ColorActual)))
                {
                    using (GraphicsPath fondo = Tema.RutaRedondeada(new Rectangle(0, 0, 45, 45), 12))
                        e.Graphics.FillPath(tinte, fondo);
                }
                TextRenderer.DrawText(e.Graphics, indicador.Icono, Tema.FuenteIconosGrande, new Rectangle(0, 0, 46, 46), indicador.ColorActual,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPadding);
            };
            tarjeta.Controls.Add(circulo);

            Label lblTexto = new Label();
            lblTexto.Text = texto;
            lblTexto.Font = Tema.Fuente;
            lblTexto.ForeColor = Tema.TextoSuave;
            lblTexto.Size = new Size(248, 42);
            lblTexto.Location = new Point(22, 64);
            tarjeta.Controls.Add(lblTexto);

            if (modulo != null && irAModulo != null)
            {
                EventHandler abrir = delegate { irAModulo(modulo, tarea); };
                Label flecha = new Label { Text = "›", Font = Tema.FuenteSubtitulo, ForeColor = Tema.TextoSuave, AutoSize = false, Size = new Size(20, 24), Location = new Point(276, 85) };
                tarjeta.Controls.Add(flecha);
                Control[] zonas = { tarjeta, franja, lblNumero, lblTexto, circulo, flecha };
                tarjeta.Paint += delegate(object sender, PaintEventArgs e) { if (tarjeta.ClientRectangle.Contains(tarjeta.PointToClient(Cursor.Position))) using (Pen borde = new Pen(Tema.Primario, 2)) using (GraphicsPath ruta = Tema.RutaRedondeada(new Rectangle(1, 1, tarjeta.Width - 3, tarjeta.Height - 3), 14)) e.Graphics.DrawPath(borde, ruta); };
                foreach (Control zona in zonas)
                {
                    zona.Cursor = Cursors.Hand;
                    zona.Click += abrir;
                    zona.MouseEnter += delegate { tarjeta.Invalidate(); };
                    zona.MouseLeave += delegate { tarjeta.Invalidate(); };
                }
            }

            panelTarjetas.Controls.Add(tarjeta);

            indicador.Franja = franja;
            indicador.Circulo = circulo;
            indicador.Numero = lblNumero;
            return indicador;
        }
    }
}
