using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace ManosSolidarias
{
    public class FormBase : Form
    {
        protected Label lblTitulo;
        protected Panel acentoTitulo;

        public FormBase(string titulo)
        {
            SuspendLayout();
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Tema.Crema;
            Font = Tema.Fuente;
            ForeColor = Tema.Texto;
            FormBorderStyle = FormBorderStyle.None;
            AutoScroll = true;
            Tema.Sombras(this);

            lblTitulo = Tema.Titulo(titulo);
            lblTitulo.Location = new Point(18, 12);
            Controls.Add(lblTitulo);

            acentoTitulo = new Panel();
            acentoTitulo.BackColor = Tema.Primario;
            acentoTitulo.Location = new Point(21, 50);
            acentoTitulo.Size = new Size(46, 4);
            Controls.Add(acentoTitulo);
        }

        public virtual bool TieneCambiosPendientes
        {
            get { return false; }
        }

        public virtual void IrATarea(string tarea)
        {
        }

        private int derechaCabecera = 1000;

        protected Button BotonCabecera(string texto, int ancho, EventHandler accion)
        {
            Button boton = Tema.BotonSecundario(texto, ancho);
            boton.Height = 30;
            boton.Font = Tema.FuentePequena;
            derechaCabecera -= ancho;
            boton.Location = new Point(derechaCabecera, 20);
            derechaCabecera -= 10;
            boton.Click += accion;
            Controls.Add(boton);
            return boton;
        }

        protected void MostrarListado(string titulo, string archivo, string procedimiento, string parametro, object valor,
                                      string columnaId, string procedimientoDetalle, string parametroDetalle, string tituloDetalle = "Detalle")
        {
            Func<DataTable> cargar = delegate
            {
                return parametro == null
                    ? BaseDatos.Consultar(procedimiento)
                    : BaseDatos.Consultar(procedimiento, BaseDatos.P(parametro, valor));
            };
            Func<int, DataTable> detalle = null;
            if (procedimientoDetalle != null)
            {
                detalle = delegate (int id) { return BaseDatos.Consultar(procedimientoDetalle, BaseDatos.Entero(parametroDetalle, id)); };
            }
            using (FormListado listado = new FormListado(titulo, archivo, cargar, columnaId, detalle, tituloDetalle))
            {
                listado.ShowDialog(this);
            }
        }

        protected void TerminarDiseno()
        {
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
