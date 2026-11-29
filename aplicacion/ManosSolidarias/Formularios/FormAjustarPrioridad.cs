using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace ManosSolidarias
{
    public class FormAjustarPrioridad : Form
    {
        private readonly int idFamilia;
        private ComboBox cboNivel;
        private TextBox txtMotivo;

        public FormAjustarPrioridad(int idFamilia, string prioridadActual)
        {
            this.idFamilia = idFamilia;

            SuspendLayout();
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            Text = "Manos Solidarias - Ajustar prioridad";
            ClientSize = new Size(520, 360);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            BackColor = Tema.Crema;
            Font = Tema.Fuente;

            Panel tarjeta = Tema.Tarjeta("Familia N.º " + idFamilia, 16, 16, 488, 270);
            Controls.Add(tarjeta);

            Label lblActual = Tema.Nota("Prioridad actual: " + prioridadActual, 460);
            lblActual.Font = Tema.FuenteNegrita;
            lblActual.ForeColor = Tema.Rojo;
            lblActual.Location = new Point(14, 50);
            tarjeta.Controls.Add(lblActual);

            int y = 82;
            cboNivel = Tema.Combo(320);
            Tema.Fila(tarjeta, "Nueva prioridad", cboNivel, ref y);

            Label lblMotivo = Tema.Etiqueta("Motivo");
            lblMotivo.Location = new Point(14, y + 2);
            tarjeta.Controls.Add(lblMotivo);

            txtMotivo = Tema.Caja(320);
            txtMotivo.Multiline = true;
            txtMotivo.Height = 90;
            txtMotivo.MaxLength = 200;
            txtMotivo.Location = new Point(142, y);
            tarjeta.Controls.Add(txtMotivo);

            Label nota = Tema.Nota("El ajuste queda guardado en el historial con su usuario.", 460);
            nota.Location = new Point(14, y + 100);
            tarjeta.Controls.Add(nota);

            Button btnGuardar = Tema.BotonPrincipal("Guardar ajuste", 200);
            btnGuardar.Location = new Point(164, 302);
            btnGuardar.Click += Guardar;
            Controls.Add(btnGuardar);

            Button btnCancelar = Tema.BotonSecundario("Cancelar", 130);
            btnCancelar.Location = new Point(374, 302);
            btnCancelar.DialogResult = DialogResult.Cancel;
            Controls.Add(btnCancelar);

            CancelButton = btnCancelar;
            Load += delegate { CargarNiveles(); };

            ResumeLayout(false);
            PerformLayout();
        }

        private void CargarNiveles()
        {
            try
            {
                DataTable niveles = BaseDatos.Consultar("sp_ListarNivelesPrioridad");
                Tema.LlenarCombo(cboNivel, niveles, "Id Nivel", "Nivel", "(Quitar ajuste y usar la prioridad calculada)");
            }
            catch (Exception ex)
            {
                Mensaje.Error(ex);
            }
        }

        private void Guardar(object sender, EventArgs e)
        {
            object nivel = Tema.ValorCombo(cboNivel);
            if (nivel != DBNull.Value && txtMotivo.Text.Trim().Length < 10)
            {
                Mensaje.Aviso("Escriba un motivo de al menos 10 caracteres para justificar el ajuste.");
                return;
            }

            try
            {
                BaseDatos.Ejecutar("sp_AjustarPrioridad",
                    BaseDatos.Entero("@IdFamilia", idFamilia),
                    BaseDatos.Entero("@IdNivel", nivel),
                    BaseDatos.Texto("@Motivo", 200, nivel == DBNull.Value ? null : txtMotivo.Text),
                    BaseDatos.Entero("@IdUsuario", Sesion.IdUsuario));
                Mensaje.Exito("La prioridad de la familia N.º " + idFamilia + " se actualizó.");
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
