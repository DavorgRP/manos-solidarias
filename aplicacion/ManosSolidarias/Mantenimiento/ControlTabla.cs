using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace ManosSolidarias
{
    // Lista de una tabla con sus botones Nuevo, Modificar y Eliminar, un buscador y los botones propios de la tabla.
    // Sirve para cualquier Entidad del Catálogo. Los botones aparecen según el rol del usuario.
    public class ControlTabla : Panel
    {
        private readonly Entidad entidad;
        private readonly int? idPadre;
        private readonly DataGridView grilla;
        private readonly TextBox txtBuscar;
        private readonly Label lblEstado;
        private DataTable datos = new DataTable();

        public ControlTabla(Entidad entidad, int? idPadre)
        {
            this.entidad = entidad;
            this.idPadre = idPadre;
            BackColor = Color.White;

            FlowLayoutPanel barra = new FlowLayoutPanel();
            barra.Dock = DockStyle.Top;
            barra.AutoSize = true;
            barra.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            barra.WrapContents = true;
            barra.BackColor = Color.White;
            barra.Padding = new Padding(0, 0, 0, 4);

            bool puedeEscribir = Sesion.Nivel <= entidad.NivelEscribir;
            if (puedeEscribir && (entidad.SpRegistrar != null || entidad.RegistrarEspecial != null))
            {
                Button boton = Boton("Nuevo", true);
                boton.Click += delegate { Nuevo(); };
                barra.Controls.Add(boton);
            }
            if (puedeEscribir && entidad.SpModificar != null)
            {
                Button boton = Boton("Modificar", false);
                boton.Click += delegate { Modificar(); };
                barra.Controls.Add(boton);
            }
            if (entidad.SpEliminar != null && Sesion.Nivel <= entidad.NivelEliminar)
            {
                Button boton = Boton("Eliminar", false);
                boton.ForeColor = Tema.Rojo;
                boton.Click += delegate { Eliminar(); };
                barra.Controls.Add(boton);
            }
            foreach (Accion a in entidad.Acciones)
            {
                Accion accion = a;
                Button boton = Boton(accion.Texto, false);
                boton.Click += delegate
                {
                    DataRow fila = FilaSeleccionada();
                    if (fila == null)
                    {
                        Mensaje.Aviso("Primero seleccione un registro de la lista.");
                        return;
                    }
                    accion.Ejecutar(this, fila);
                };
                barra.Controls.Add(boton);
            }

            Button btnActualizar = Boton("Actualizar", false);
            btnActualizar.Click += delegate { Recargar(); };
            barra.Controls.Add(btnActualizar);

            Label lblBuscar = new Label();
            lblBuscar.Text = "Buscar";
            lblBuscar.Font = Tema.Fuente;
            lblBuscar.ForeColor = Tema.TextoSuave;
            lblBuscar.AutoSize = true;
            lblBuscar.Margin = new Padding(10, 10, 4, 0);
            barra.Controls.Add(lblBuscar);

            txtBuscar = Tema.Caja(200);
            txtBuscar.Margin = new Padding(0, 7, 0, 0);
            txtBuscar.TextChanged += delegate { Filtrar(); };
            barra.Controls.Add(txtBuscar);

            lblEstado = Tema.Nota("", 400);
            lblEstado.Dock = DockStyle.Bottom;
            lblEstado.Height = 24;
            lblEstado.TextAlign = ContentAlignment.MiddleLeft;

            grilla = Tema.Grilla();
            grilla.Dock = DockStyle.Fill;
            // Estas listas tienen muchas columnas: cada una toma el ancho de su contenido y, si no caben, aparece la barra horizontal.
            grilla.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;
            grilla.CellDoubleClick += delegate (object sender, DataGridViewCellEventArgs e)
            {
                if (e.RowIndex >= 0 && puedeEscribir && entidad.SpModificar != null)
                {
                    Modificar();
                }
            };

            // El control que ocupa el resto (Fill) se agrega primero.
            Controls.Add(grilla);
            Controls.Add(lblEstado);
            Controls.Add(barra);
        }

        private static Button Boton(string texto, bool principal)
        {
            int ancho = TextRenderer.MeasureText(texto, Tema.FuenteNegrita).Width + 38;
            Button boton = principal ? Tema.BotonPrincipal(texto, ancho) : Tema.BotonSecundario(texto, ancho);
            boton.Height = 34;
            boton.Margin = new Padding(0, 0, 8, 6);
            return boton;
        }

        // ---------- Lista ----------

        public void Recargar()
        {
            try
            {
                SqlParameter[] ps = entidad.ParamsListar == null ? new SqlParameter[0] : entidad.ParamsListar(idPadre);
                datos = BaseDatos.Consultar(entidad.SpListar, ps);
                grilla.DataSource = datos;
                Filtrar();
            }
            catch (Exception ex)
            {
                Mensaje.Error(ex);
            }
        }

        private void Filtrar()
        {
            string texto = txtBuscar.Text.Trim();
            try
            {
                if (texto == "")
                {
                    datos.DefaultView.RowFilter = "";
                }
                else
                {
                    StringBuilder limpio = new StringBuilder();
                    foreach (char letra in texto)
                    {
                        if (letra == '[' || letra == ']' || letra == '%' || letra == '*')
                        {
                            limpio.Append('[').Append(letra).Append(']');
                        }
                        else if (letra == '\'')
                        {
                            limpio.Append("''");
                        }
                        else
                        {
                            limpio.Append(letra);
                        }
                    }
                    List<string> partes = new List<string>();
                    foreach (DataColumn columna in datos.Columns)
                    {
                        partes.Add("CONVERT([" + columna.ColumnName.Replace("]", "\\]") + "], 'System.String') LIKE '%" + limpio + "%'");
                    }
                    datos.DefaultView.RowFilter = string.Join(" OR ", partes.ToArray());
                }
            }
            catch (Exception)
            {
                datos.DefaultView.RowFilter = "";
            }
            lblEstado.Text = datos.DefaultView.Count + " registro(s)";
        }

        private DataRow FilaSeleccionada()
        {
            if (grilla.CurrentRow == null)
            {
                return null;
            }
            DataRowView vista = grilla.CurrentRow.DataBoundItem as DataRowView;
            if (vista == null)
            {
                return null;
            }
            return vista.Row;
        }

        // ---------- Nuevo, Modificar, Eliminar ----------

        private void Nuevo()
        {
            int idCreado;
            if (Operaciones.Nuevo(FindForm(), entidad, idPadre, out idCreado))
            {
                Recargar();
            }
        }

        private void Modificar()
        {
            DataRow fila = FilaSeleccionada();
            if (fila == null)
            {
                Mensaje.Aviso("Primero seleccione un registro de la lista.");
                return;
            }
            if (Operaciones.Modificar(FindForm(), entidad, Convert.ToInt32(fila[entidad.ColId]), idPadre, fila))
            {
                Recargar();
            }
        }

        private void Eliminar()
        {
            DataRow fila = FilaSeleccionada();
            if (fila == null)
            {
                Mensaje.Aviso("Primero seleccione un registro de la lista.");
                return;
            }
            if (Operaciones.Eliminar(FindForm(), entidad, Convert.ToInt32(fila[entidad.ColId]), Operaciones.Resumen(fila)))
            {
                Recargar();
            }
        }
    }
}
