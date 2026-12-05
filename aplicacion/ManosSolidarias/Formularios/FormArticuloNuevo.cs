using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace ManosSolidarias
{
    public class FormArticuloNuevo : Form
    {
        private TextBox txtNombre;
        private ComboBox cboCategoria;
        private TextBox txtCategoriaNueva;
        private ComboBox cboUnidad;
        private CheckBox chkPerecedero;
        private NumericUpDown nudMinimo;

        public int IdArticulo { get; private set; }

        public FormArticuloNuevo(string nombreSugerido)
        {
            SuspendLayout();
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            Text = "Manos Solidarias - Artículo nuevo";
            ClientSize = new Size(520, 430);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            BackColor = Tema.Crema;
            Font = Tema.Fuente;

            Panel tarjeta = Tema.Tarjeta("Registrar un producto nuevo", 16, 16, 488, 340);
            Controls.Add(tarjeta);
            int y = 52;

            txtNombre = Tema.Caja(320);
            txtNombre.MaxLength = 80;
            txtNombre.Text = nombreSugerido;
            txtNombre.PlaceholderText = "Ejemplo: Lentejas";
            Tema.Fila(tarjeta, "Nombre", txtNombre, ref y);

            cboCategoria = Tema.Combo(320);
            Tema.Fila(tarjeta, "Categoría", cboCategoria, ref y);

            if (Sesion.EsSupervisorOSuperior)
            {
                txtCategoriaNueva = Tema.Caja(320);
                txtCategoriaNueva.MaxLength = 50;
                txtCategoriaNueva.PlaceholderText = "Solo si no está en la lista";
                Tema.Fila(tarjeta, "O una nueva", txtCategoriaNueva, ref y);
            }

            cboUnidad = Tema.Combo(160);
            cboUnidad.Items.AddRange(new object[] { "kg", "litro", "unidad", "caja", "sobre" });
            cboUnidad.SelectedIndex = 0;
            Tema.Fila(tarjeta, "Unidad", cboUnidad, ref y);

            nudMinimo = Tema.Numero(160, 2, 100000);
            Tema.Fila(tarjeta, "Stock mínimo", nudMinimo, ref y);

            chkPerecedero = Tema.Casilla("Vence (tiene fecha de vencimiento)");
            chkPerecedero.Location = new Point(142, y);
            tarjeta.Controls.Add(chkPerecedero);
            y += 34;

            Label nota = Tema.Nota(Sesion.EsSupervisorOSuperior
                ? "El stock mínimo es la cantidad por debajo de la cual el sistema avisa que falta el producto."
                : "Si la categoría que necesita no está en la lista, pídala a su Supervisor.", 460);
            nota.AutoSize = false;
            nota.Size = new Size(460, 40);
            nota.Location = new Point(14, y);
            tarjeta.Controls.Add(nota);

            Button btnGuardar = Tema.BotonPrincipal("Guardar artículo", 200);
            btnGuardar.Location = new Point(164, 372);
            btnGuardar.Click += Guardar;
            Controls.Add(btnGuardar);

            Button btnCancelar = Tema.BotonSecundario("Cancelar", 130);
            btnCancelar.Location = new Point(374, 372);
            btnCancelar.DialogResult = DialogResult.Cancel;
            Controls.Add(btnCancelar);

            AcceptButton = btnGuardar;
            CancelButton = btnCancelar;
            Load += delegate { CargarCategorias(); };

            ResumeLayout(false);
            PerformLayout();
        }

        private void CargarCategorias()
        {
            try
            {
                Tema.LlenarCombo(cboCategoria, BaseDatos.Consultar("sp_ListarCategorias"), "Id Categoría", "Categoría", "(Elija una categoría)");
            }
            catch (Exception ex)
            {
                Mensaje.Error(ex);
            }
        }

        private void Guardar(object sender, EventArgs e)
        {
            string nombre = txtNombre.Text.Trim();
            string categoriaNueva = txtCategoriaNueva == null ? "" : txtCategoriaNueva.Text.Trim();
            object idCategoria = Tema.ValorCombo(cboCategoria);

            if (nombre.Length < 3)
            {
                Mensaje.Aviso("Escriba el nombre del artículo (al menos 3 letras).");
                txtNombre.Focus();
                return;
            }
            if (idCategoria == DBNull.Value && categoriaNueva == "")
            {
                Mensaje.Aviso("Elija la categoría del artículo.");
                cboCategoria.Focus();
                return;
            }

            string resumen = nombre + " (" + cboUnidad.Text + (chkPerecedero.Checked ? ", vence" : ", no vence") + ")";
            if (!Mensaje.Confirmar("¿Registrar el artículo nuevo " + resumen + "?"))
            {
                return;
            }

            try
            {
                int idNuevo = 0;
                object categoria = idCategoria;
                BaseDatos.EnTransaccion(delegate (SqlConnection conexion, SqlTransaction transaccion)
                {
                    if (categoriaNueva != "")
                    {
                        categoria = Convert.ToInt32(BaseDatos.Escalar(conexion, transaccion, "sp_RegistrarCategoria",
                            BaseDatos.Texto("@NombreCategoria", 50, categoriaNueva),
                            BaseDatos.Entero("@IdUsuario", Sesion.IdUsuario)));
                    }
                    idNuevo = Convert.ToInt32(BaseDatos.Escalar(conexion, transaccion, "sp_RegistrarArticulo",
                        BaseDatos.Entero("@IdCategoria", categoria),
                        BaseDatos.Texto("@NombreArticulo", 80, nombre),
                        BaseDatos.Texto("@Unidad", 10, cboUnidad.Text),
                        BaseDatos.P("@EsPerecedero", chkPerecedero.Checked),
                        BaseDatos.Decimal("@StockMinimo", nudMinimo.Value),
                        BaseDatos.Entero("@IdUsuario", Sesion.IdUsuario)));
                });
                IdArticulo = idNuevo;

                Mensaje.Exito("El artículo \"" + nombre + "\" quedó registrado y seleccionado en la donación.");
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
