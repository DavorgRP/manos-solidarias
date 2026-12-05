using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace ManosSolidarias
{
    public class FormReportes : FormBase
    {
        private ComboBox cboReporte;
        private NumericUpDown nudAnio;
        private Label lblAnio;
        private ComboBox cboEmergencia;
        private Label lblEmergencia;
        private CheckBox chkTodoPais;
        private DataGridView dgvReporte;
        private Label lblTotal;
        private string nombreReporte = "Reporte";

        public FormReportes() : base("Reportes e informes")
        {
            Panel tarjeta = Tema.Tarjeta("Elija el reporte", 20, 60, 980, 130);
            Controls.Add(tarjeta);

            cboReporte = Tema.Combo(340);
            cboReporte.Items.AddRange(new object[]
            {
                "Familias por atender (por prioridad)",
                "Emergencias activas",
                "Entregas por emergencia",
                "Donantes del año (para rendir cuentas)",
                "Artículos con stock bajo en mi sucursal",
                "Resumen nacional por departamento"
            });
            cboReporte.Location = new Point(14, 54);
            cboReporte.SelectedIndexChanged += delegate { MostrarFiltros(); };
            tarjeta.Controls.Add(cboReporte);

            lblAnio = Tema.Etiqueta("Año");
            lblAnio.Size = new Size(40, 24);
            lblAnio.Location = new Point(370, 56);
            tarjeta.Controls.Add(lblAnio);
            nudAnio = Tema.Numero(80, 0, 2100);
            nudAnio.Minimum = 2020;
            nudAnio.ThousandsSeparator = false;
            nudAnio.Value = DateTime.Today.Year;
            nudAnio.Location = new Point(412, 54);
            tarjeta.Controls.Add(nudAnio);

            lblEmergencia = Tema.Etiqueta("Emergencia");
            lblEmergencia.Size = new Size(90, 24);
            lblEmergencia.Location = new Point(370, 56);
            tarjeta.Controls.Add(lblEmergencia);
            cboEmergencia = Tema.Combo(240);
            cboEmergencia.Location = new Point(462, 54);
            tarjeta.Controls.Add(cboEmergencia);

            chkTodoPais = Tema.Casilla("Ver todo el país");
            chkTodoPais.Location = new Point(14, 92);
            tarjeta.Controls.Add(chkTodoPais);

            Button btnGenerar = Tema.BotonPrincipal("Generar", 120);
            btnGenerar.Location = new Point(720, 50);
            btnGenerar.Click += Generar;
            tarjeta.Controls.Add(btnGenerar);

            Button btnExportar = Tema.BotonSecundario("Exportar a Excel", 120);
            btnExportar.Location = new Point(846, 50);
            btnExportar.Font = Tema.FuentePequena;
            btnExportar.Click += Exportar;
            tarjeta.Controls.Add(btnExportar);

            lblTotal = Tema.Nota("", 500);
            lblTotal.Font = Tema.FuenteNegrita;
            lblTotal.ForeColor = Tema.Primario;
            lblTotal.TextAlign = ContentAlignment.MiddleRight;
            lblTotal.Location = new Point(466, 94);
            tarjeta.Controls.Add(lblTotal);

            MostrarFiltros();

            dgvReporte = Tema.Grilla();
            dgvReporte.Location = new Point(20, 202);
            dgvReporte.Size = new Size(980, 450);
            Controls.Add(dgvReporte);

            Load += delegate
            {
                try
                {
                    Tema.LlenarCombo(cboEmergencia, BaseDatos.Consultar("sp_EmergenciasActivas", BaseDatos.Entero("@IdDepartamento", DBNull.Value)),
                        "Id Emergencia", "Emergencia", null);
                }
                catch (Exception ex)
                {
                    Mensaje.Error(ex);
                }
                cboReporte.SelectedIndex = 0;
            };

            TerminarDiseno();
        }

        private void MostrarFiltros()
        {
            int indice = cboReporte.SelectedIndex;
            lblAnio.Visible = indice == 3;
            nudAnio.Visible = indice == 3;
            lblEmergencia.Visible = indice == 2;
            cboEmergencia.Visible = indice == 2;
            chkTodoPais.Visible = Sesion.EsAdministrador && (indice == 0 || indice == 1 || indice == 3);
        }

        private object Departamento()
        {
            if (chkTodoPais.Checked)
            {
                return DBNull.Value;
            }
            return Sesion.IdDepartamento;
        }

        public override void IrATarea(string tarea)
        {
            if (tarea == "Emergencias")
            {
                cboReporte.SelectedIndex = 1;
            }
            else if (tarea == "FamiliasPais")
            {
                cboReporte.SelectedIndex = 0;
            }
            else
            {
                return;
            }
            if (Sesion.EsAdministrador)
            {
                chkTodoPais.Checked = true;
            }
            Generar(null, null);
        }

        private void Generar(object sender, EventArgs e)
        {
            try
            {
                DataTable tabla = null;
                switch (cboReporte.SelectedIndex)
                {
                    case 0:
                        tabla = BaseDatos.Consultar("sp_FamiliasPorAtender", BaseDatos.Entero("@IdDepartamento", Departamento()));
                        break;
                    case 1:
                        tabla = BaseDatos.Consultar("sp_EmergenciasActivas", BaseDatos.Entero("@IdDepartamento", Departamento()));
                        break;
                    case 2:
                        if (cboEmergencia.SelectedValue == null)
                        {
                            Mensaje.Aviso("No hay emergencias activas para elegir.");
                            return;
                        }
                        tabla = BaseDatos.Consultar("sp_EntregasPorEmergencia", BaseDatos.Entero("@IdEmergencia", cboEmergencia.SelectedValue));
                        break;
                    case 3:
                        tabla = BaseDatos.Consultar("sp_ReporteDonantes",
                            BaseDatos.Entero("@Anio", (int)nudAnio.Value),
                            BaseDatos.Entero("@IdDepartamento", Departamento()));
                        break;
                    case 4:
                        tabla = BaseDatos.Consultar("sp_ArticulosStockBajo", BaseDatos.Entero("@IdSucursal", Sesion.IdSucursal));
                        break;
                    case 5:
                        tabla = BaseDatos.Consultar("sp_ResumenNacional");
                        break;
                }
                if (tabla == null)
                {
                    Mensaje.Aviso("Elija un reporte de la lista.");
                    return;
                }
                dgvReporte.DataSource = tabla;
                string[] nombres = { "FamiliasPorAtender", "EmergenciasActivas", "EntregasPorEmergencia", "Donantes", "StockBajo", "ResumenNacional" };
                nombreReporte = nombres[cboReporte.SelectedIndex];
                lblTotal.Text = tabla.Rows.Count == 0
                    ? "El reporte no tiene resultados."
                    : tabla.Rows.Count + " fila(s) · generado a las " + DateTime.Now.ToString("HH:mm");
            }
            catch (Exception ex)
            {
                Mensaje.Error(ex);
            }
        }

        private void Exportar(object sender, EventArgs e)
        {
            if (dgvReporte.Rows.Count == 0)
            {
                Mensaje.Aviso("Primero genere un reporte.");
                return;
            }
            Exportador.GrillaAExcel(dgvReporte, "Reporte_" + nombreReporte);
        }
    }
}
