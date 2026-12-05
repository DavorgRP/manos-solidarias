using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace ManosSolidarias
{
    public class FormListado : Form
    {
        private readonly string nombreArchivo;
        private readonly Func<DataTable> cargar;
        private readonly string columnaId;
        private readonly Func<int, DataTable> cargarDetalle;
        private readonly string nombreDetalle;

        private readonly DataGridView grilla;
        private readonly DataGridView grillaDetalle;
        private readonly TextBox txtBuscar;
        private readonly Label lblCantidad;
        private readonly Label lblDetalle;
        private DataTable datos;

        public FormListado(string titulo, string nombreArchivo, Func<DataTable> cargar)
            : this(titulo, nombreArchivo, cargar, null, null, null)
        {
        }

        public FormListado(string titulo, string nombreArchivo, Func<DataTable> cargar,
                           string columnaId, Func<int, DataTable> cargarDetalle, string nombreDetalle)
        {
            this.nombreArchivo = nombreArchivo;
            this.cargar = cargar;
            this.columnaId = columnaId;
            this.cargarDetalle = cargarDetalle;
            this.nombreDetalle = nombreDetalle;
            bool conDetalle = cargarDetalle != null;

            SuspendLayout();
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            Text = "Manos Solidarias - " + titulo;
            ClientSize = new Size(1000, 700);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            BackColor = Tema.Crema;
            Font = Tema.Fuente;

            Label lblTitulo = Tema.Titulo(titulo);
            lblTitulo.Location = new Point(18, 10);
            Controls.Add(lblTitulo);

            Panel tarjeta = Tema.Tarjeta("Registros", 16, 56, 968, conDetalle ? 316 : 578);
            Controls.Add(tarjeta);

            Label lblBuscar = Tema.Etiqueta("Buscar");
            lblBuscar.Size = new Size(60, 24);
            lblBuscar.Location = new Point(14, 52);
            tarjeta.Controls.Add(lblBuscar);

            txtBuscar = Tema.Caja(300);
            txtBuscar.Location = new Point(76, 50);
            txtBuscar.TextChanged += delegate { Filtrar(); };
            tarjeta.Controls.Add(txtBuscar);

            lblCantidad = Tema.Nota("", 220);
            lblCantidad.Location = new Point(390, 54);
            tarjeta.Controls.Add(lblCantidad);

            Button btnActualizar = Tema.BotonSecundario("Actualizar", 120);
            btnActualizar.Height = 30;
            btnActualizar.Font = Tema.FuentePequena;
            btnActualizar.Location = new Point(660, 48);
            btnActualizar.Click += delegate { Cargar(); };
            tarjeta.Controls.Add(btnActualizar);

            Button btnExportar = Tema.BotonSecundario("Exportar a Excel", 160);
            btnExportar.Height = 30;
            btnExportar.Font = Tema.FuentePequena;
            btnExportar.Location = new Point(790, 48);
            btnExportar.Click += delegate { Exportador.GrillaAExcel(grilla, nombreArchivo); };
            tarjeta.Controls.Add(btnExportar);

            grilla = Grilla();
            grilla.Location = new Point(14, 90);
            grilla.Size = new Size(940, conDetalle ? 212 : 474);
            tarjeta.Controls.Add(grilla);

            if (conDetalle)
            {
                grilla.SelectionChanged += delegate { CargarDetalle(); };

                Panel tarjetaDetalle = Tema.Tarjeta(nombreDetalle, 16, 384, 968, 250);
                Controls.Add(tarjetaDetalle);

                lblDetalle = Tema.Nota("Elija un registro de la lista de arriba para ver su detalle.", 600);
                lblDetalle.Location = new Point(14, 52);
                tarjetaDetalle.Controls.Add(lblDetalle);

                Button btnExportarDetalle = Tema.BotonSecundario("Exportar detalle", 160);
                btnExportarDetalle.Height = 30;
                btnExportarDetalle.Font = Tema.FuentePequena;
                btnExportarDetalle.Location = new Point(790, 44);
                btnExportarDetalle.Click += delegate { Exportador.GrillaAExcel(grillaDetalle, nombreArchivo + "_" + nombreDetalle); };
                tarjetaDetalle.Controls.Add(btnExportarDetalle);

                grillaDetalle = Grilla();
                grillaDetalle.Location = new Point(14, 82);
                grillaDetalle.Size = new Size(940, 154);
                tarjetaDetalle.Controls.Add(grillaDetalle);
            }

            Button btnCerrar = Tema.BotonPrincipal("Cerrar", 160);
            btnCerrar.Location = new Point(824, 648);
            btnCerrar.DialogResult = DialogResult.Cancel;
            Controls.Add(btnCerrar);
            CancelButton = btnCerrar;

            Load += delegate { Cargar(); };

            ResumeLayout(false);
            PerformLayout();
        }

        private static DataGridView Grilla()
        {
            DataGridView grilla = Tema.Grilla();
            grilla.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;
            grilla.ScrollBars = ScrollBars.Both;
            return grilla;
        }

        private void Cargar()
        {
            try
            {
                datos = cargar();
                grilla.DataSource = datos.DefaultView;
                Filtrar();
            }
            catch (Exception ex)
            {
                Mensaje.Error(ex);
            }
        }

        private void Filtrar()
        {
            if (datos == null)
            {
                return;
            }
            string texto = txtBuscar.Text.Trim();
            if (texto == "")
            {
                datos.DefaultView.RowFilter = "";
            }
            else
            {
                string patron = texto.Replace("'", "''").Replace("[", "[[]").Replace("]", "[]]")
                                     .Replace("*", "[*]").Replace("%", "[%]");
                List<string> condiciones = new List<string>();
                foreach (DataColumn columna in datos.Columns)
                {
                    string nombre = "[" + columna.ColumnName.Replace("]", "\\]") + "]";
                    if (columna.DataType == typeof(string))
                    {
                        condiciones.Add(nombre + " LIKE '%" + patron + "%'");
                    }
                    else if (columna.DataType != typeof(byte[]))
                    {
                        condiciones.Add("CONVERT(" + nombre + ", 'System.String') LIKE '%" + patron + "%'");
                    }
                }
                datos.DefaultView.RowFilter = string.Join(" OR ", condiciones);
            }
            lblCantidad.Text = datos.DefaultView.Count + " de " + datos.Rows.Count + " registro(s)";
        }

        private void CargarDetalle()
        {
            if (grillaDetalle == null)
            {
                return;
            }
            object id = grilla.CurrentRow == null ? null : Tema.ValorFila(grilla, columnaId);
            if (id == null || id == DBNull.Value)
            {
                grillaDetalle.DataSource = null;
                return;
            }
            try
            {
                DataTable detalle = cargarDetalle(Convert.ToInt32(id));
                grillaDetalle.DataSource = detalle;
                lblDetalle.Text = nombreDetalle + " del registro N.º " + id + ": " + detalle.Rows.Count + " fila(s).";
            }
            catch (Exception ex)
            {
                Mensaje.Error(ex);
            }
        }
    }
}
