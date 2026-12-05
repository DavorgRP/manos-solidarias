using System;
using System.Drawing;
using System.Windows.Forms;

namespace ManosSolidarias
{
    public class FormHistorial : FormBase
    {
        private DateTimePicker dtpDesde;
        private DateTimePicker dtpHasta;
        private ComboBox cboModulo;
        private Label lblTotal;
        private DataGridView dgvHistorial;

        public FormHistorial() : base("Historial de actividades")
        {
            Panel tarjeta = Tema.Tarjeta("Filtros", 20, 60, 980, 150);
            Controls.Add(tarjeta);

            Label lblDesde = Tema.Etiqueta("Desde");
            lblDesde.Size = new Size(60, 24);
            lblDesde.Location = new Point(14, 56);
            tarjeta.Controls.Add(lblDesde);

            dtpDesde = Tema.Fecha(140);
            dtpDesde.Value = DateTime.Today.AddDays(-30);
            dtpDesde.Location = new Point(76, 54);
            tarjeta.Controls.Add(dtpDesde);

            Label lblHasta = Tema.Etiqueta("Hasta");
            lblHasta.Size = new Size(60, 24);
            lblHasta.Location = new Point(236, 56);
            tarjeta.Controls.Add(lblHasta);

            dtpHasta = Tema.Fecha(140);
            dtpHasta.Value = DateTime.Today;
            dtpHasta.Location = new Point(298, 54);
            tarjeta.Controls.Add(dtpHasta);

            Label lblModulo = Tema.Etiqueta("Módulo");
            lblModulo.Size = new Size(70, 24);
            lblModulo.Location = new Point(458, 56);
            tarjeta.Controls.Add(lblModulo);

            cboModulo = Tema.Combo(190);
            cboModulo.Items.AddRange(new object[]
            {
                "(Todos)", "Seguridad", "Territorio", "Familias", "Instituciones",
                "Emergencias", "Donaciones", "Inventario", "Entregas", "Transferencias"
            });
            cboModulo.SelectedIndex = 0;
            cboModulo.Location = new Point(530, 54);
            tarjeta.Controls.Add(cboModulo);

            Button btnBuscar = Tema.BotonPrincipal("Ver historial", 220);
            btnBuscar.Location = new Point(744, 50);
            btnBuscar.Click += delegate { Cargar(); };
            tarjeta.Controls.Add(btnBuscar);

            Button btnExportar = Tema.BotonSecundario("Exportar a Excel", 220);
            btnExportar.Height = 30;
            btnExportar.Font = Tema.FuentePequena;
            btnExportar.Location = new Point(744, 96);
            btnExportar.Click += delegate { Exportador.GrillaAExcel(dgvHistorial, "Historial"); };
            tarjeta.Controls.Add(btnExportar);

            Label lblAlcance = Tema.Nota(TextoAlcance(), 720);
            lblAlcance.Location = new Point(14, 100);
            tarjeta.Controls.Add(lblAlcance);

            lblTotal = Tema.Nota("", 960);
            lblTotal.Font = Tema.FuenteNegrita;
            lblTotal.ForeColor = Tema.Primario;
            lblTotal.Location = new Point(20, 220);
            Controls.Add(lblTotal);

            dgvHistorial = Tema.Grilla();
            dgvHistorial.Location = new Point(20, 248);
            dgvHistorial.Size = new Size(980, 404);
            dgvHistorial.DataBindingComplete += delegate
            {
                if (dgvHistorial.Columns.Contains("Fecha y Hora"))
                {
                    dgvHistorial.Columns["Fecha y Hora"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
                }
                if (dgvHistorial.Columns.Contains("Descripción"))
                {
                    dgvHistorial.Columns["Descripción"].FillWeight = 260;
                }
            };
            Controls.Add(dgvHistorial);

            Load += delegate { Cargar(); };

            TerminarDiseno();
        }

        private static string TextoAlcance()
        {
            if (Sesion.EsAdministrador)
            {
                return "Como Administrador (nivel 1) usted ve las acciones de todos los usuarios de todas las sucursales.";
            }
            if (Sesion.EsSupervisorOSuperior)
            {
                return "Como Supervisor (nivel 2) usted ve sus acciones y las de los empleados de " + Sesion.Sucursal + ".";
            }
            return "Como Empleado (nivel 3) usted ve solo las acciones que registró con su usuario.";
        }

        public override void IrATarea(string tarea)
        {
            if (tarea != "Hoy" && tarea != "EntregasHoy")
            {
                return;
            }
            dtpDesde.Value = DateTime.Today;
            dtpHasta.Value = DateTime.Today;
            cboModulo.SelectedIndex = tarea == "EntregasHoy" ? cboModulo.Items.IndexOf("Entregas") : 0;
            Cargar();
        }

        private void Cargar()
        {
            if (dtpDesde.Value.Date > dtpHasta.Value.Date)
            {
                Mensaje.Aviso("La fecha inicial no puede ser mayor que la fecha final.");
                return;
            }

            object modulo = DBNull.Value;
            if (cboModulo.SelectedIndex > 0)
            {
                modulo = cboModulo.Text;
            }

            try
            {
                dgvHistorial.DataSource = BaseDatos.Consultar("sp_ListarHistorial",
                    BaseDatos.Entero("@IdUsuario", Sesion.IdUsuario),
                    BaseDatos.Fecha("@FechaDesde", dtpDesde.Value.Date),
                    BaseDatos.Fecha("@FechaHasta", dtpHasta.Value.Date),
                    BaseDatos.Texto("@Modulo", 20, modulo == DBNull.Value ? null : modulo.ToString()));
                lblTotal.Text = dgvHistorial.Rows.Count + " acción(es) encontradas.";
            }
            catch (Exception ex)
            {
                Mensaje.Error(ex);
            }
        }
    }
}
