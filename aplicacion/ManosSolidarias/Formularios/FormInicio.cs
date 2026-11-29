using System;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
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

            // Banner de bienvenida con degradado.
            Panel banner = new Panel();
            banner.Tag = "tarjeta";
            banner.Location = new Point(20, 18);
            banner.Size = new Size(924, 96);
            Tema.Redondear(banner, 12);
            banner.Paint += PintarBanner;
            Controls.Add(banner);

            panelTarjetas = new FlowLayoutPanel();
            panelTarjetas.Location = new Point(14, 124);
            panelTarjetas.Size = new Size(960, 296);
            panelTarjetas.BackColor = Tema.Crema;
            Tema.Sombras(panelTarjetas);
            Controls.Add(panelTarjetas);

            Panel consejos = Tema.Tarjeta("Recuerde", 20, 428, 924, 172);
            Controls.Add(consejos);

            string[] lineas =
            {
                "Las entregas toman primero el lote que vence antes; el sistema lo reparte automáticamente.",
                "Una familia no puede recibir ayuda dos veces en menos de 7 días.",
                "Si a su sucursal le falta un producto, pídalo a otra sucursal en Transferencias.",
                "Los productos vencidos no se entregan: deben darse de baja en Inventario."
            };
            // Cada consejo lleva un punto de un color distinto.
            Color[] colores = { Tema.Rojo, Tema.Ambar, Tema.Azul, Tema.Turquesa };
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

                Label texto = Tema.Nota(linea, 860);
                texto.Font = Tema.Fuente;
                texto.ForeColor = Tema.Texto;
                texto.Location = new Point(36, y);
                consejos.Controls.Add(texto);
                y += 28;
            }

            lblActualizado = Tema.Nota("", 500);
            lblActualizado.Location = new Point(20, 614);
            Controls.Add(lblActualizado);

            Button btnActualizar = Tema.BotonSecundario("Actualizar", 120);
            btnActualizar.Height = 30;
            btnActualizar.Font = Tema.FuentePequena;
            btnActualizar.Location = new Point(824, 608);
            btnActualizar.Click += delegate { CargarIndicadores(); };
            Controls.Add(btnActualizar);

            // Cada tarjeta lleva directamente a su tarea (no solo al módulo).
            indFamilias = AgregarTarjeta("Familias por atender en " + Sesion.Departamento, Tema.Rojo, "Familias", "PorAtender", "\uE716");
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
            Rectangle zona = new Rectangle(0, 0, 924, 96);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;

            using (LinearGradientBrush degradado = new LinearGradientBrush(zona, Tema.RojoVivo, Tema.Vino, 0F))
            {
                g.FillRectangle(degradado, zona);
            }
            using (SolidBrush velo = new SolidBrush(Color.FromArgb(22, 255, 255, 255)))
            {
                g.FillEllipse(velo, 720, -70, 220, 220);
                g.FillEllipse(velo, 620, 30, 140, 140);
            }
            using (Font fuenteSaludo = new Font("Segoe UI Semibold", 17F))
            using (SolidBrush blanco = new SolidBrush(Color.White))
            using (SolidBrush suave = new SolidBrush(Color.FromArgb(230, 255, 255, 255)))
            {
                g.DrawString("Bienvenido(a), " + Sesion.NombreCompleto, fuenteSaludo, blanco, 24, 16);
                g.DrawString(Sesion.Sucursal + "  ·  " + Sesion.Departamento + "  ·  " + Sesion.Rol, Tema.Fuente, suave, 27, 54);
            }
        }

        private void CargarIndicadores()
        {
            try
            {
                int familias = BaseDatos.Consultar("sp_FamiliasPorAtender", BaseDatos.Entero("@IdDepartamento", Sesion.IdDepartamento)).Rows.Count;
                int porVencer = BaseDatos.Consultar("sp_ProductosPorVencer", BaseDatos.Entero("@IdSucursal", Sesion.IdSucursal), BaseDatos.Entero("@Dias", 30)).Rows.Count;
                int vencidos = BaseDatos.Consultar("sp_ProductosVencidos", BaseDatos.Entero("@IdSucursal", Sesion.IdSucursal)).Rows.Count;
                int stockBajo = BaseDatos.Consultar("sp_ArticulosStockBajo", BaseDatos.Entero("@IdSucursal", Sesion.IdSucursal)).Rows.Count;
                int emergencias = BaseDatos.Consultar("sp_EmergenciasActivas", BaseDatos.Entero("@IdDepartamento", Sesion.IdDepartamento)).Rows.Count;

                DataTable transferencias = BaseDatos.Consultar("sp_TransferenciasSucursal", BaseDatos.Entero("@IdSucursal", Sesion.IdSucursal));
                int solicitudes = 0;
                foreach (DataRow fila in transferencias.Rows)
                {
                    if (fila["Estado"].ToString() == "Solicitada" && fila["Sucursal de Origen"].ToString() == Sesion.Sucursal)
                    {
                        solicitudes++;
                    }
                }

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
                Mensaje.Error(ex);
            }
        }

        // En cero la tarjeta se pinta de verde (todo en orden); con pendientes, del color de alerta.
        private static void Mostrar(Indicador indicador, int valor)
        {
            Color color = valor == 0 ? Tema.Verde : indicador.ColorAlerta;
            indicador.ColorActual = color;
            indicador.Numero.Text = valor.ToString();
            indicador.Numero.ForeColor = color;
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
            tarjeta.Size = new Size(300, 130);
            tarjeta.Margin = new Padding(6);
            Tema.Redondear(tarjeta, 10);

            Panel franja = new Panel();
            franja.BackColor = Tema.BordeFuerte;
            franja.Location = new Point(0, 20);
            franja.Size = new Size(4, 90);
            tarjeta.Controls.Add(franja);

            Label lblNumero = new Label();
            lblNumero.Text = "…";
            lblNumero.Font = new Font("Segoe UI Semibold", 30F);
            lblNumero.ForeColor = Tema.BordeFuerte;
            lblNumero.AutoSize = true;
            lblNumero.Location = new Point(20, 12);
            tarjeta.Controls.Add(lblNumero);

            // Círculo teñido con el icono del indicador.
            Panel circulo = new Panel();
            circulo.BackColor = Color.White;
            circulo.Location = new Point(236, 18);
            circulo.Size = new Size(46, 46);
            circulo.Paint += delegate (object sender, PaintEventArgs e)
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (SolidBrush tinte = new SolidBrush(Color.FromArgb(34, indicador.ColorActual)))
                {
                    e.Graphics.FillEllipse(tinte, 0, 0, 45, 45);
                }
                TextRenderer.DrawText(e.Graphics, indicador.Icono, Tema.FuenteIconosGrande, new Rectangle(0, 0, 46, 46), indicador.ColorActual,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPadding);
            };
            tarjeta.Controls.Add(circulo);

            Label lblTexto = new Label();
            lblTexto.Text = texto;
            lblTexto.Font = Tema.Fuente;
            lblTexto.ForeColor = Tema.TextoSuave;
            lblTexto.Size = new Size(262, 44);
            lblTexto.Location = new Point(22, 76);
            tarjeta.Controls.Add(lblTexto);

            if (modulo != null && irAModulo != null)
            {
                EventHandler abrir = delegate { irAModulo(modulo, tarea); };
                Control[] zonas = { tarjeta, franja, lblNumero, lblTexto, circulo };
                foreach (Control zona in zonas)
                {
                    zona.Cursor = Cursors.Hand;
                    zona.Click += abrir;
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
