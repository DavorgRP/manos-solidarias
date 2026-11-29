using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace ManosSolidarias
{
    // Módulo nuevo: todas las tablas del sistema en un solo lugar, cada una con Nuevo, Modificar y Eliminar.
    // Las tablas "hijas" (integrantes, productos de una donación o de una entrega, lotes de una transferencia)
    // se abren con el botón correspondiente de su tabla principal.
    public class FormMantenimiento : FormBase
    {
        private readonly ComboBox cboTabla;
        private readonly Panel tarjeta;
        private readonly Label lblNota;
        private readonly List<string> nombres = new List<string>();
        private readonly List<Func<Entidad>> tablas = new List<Func<Entidad>>();
        private ControlTabla tablaActual;

        public FormMantenimiento() : base("Mantenimiento de datos")
        {
            tarjeta = Tema.Tarjeta("Elija la tabla que quiere revisar", 20, 60, 980, 600);
            Controls.Add(tarjeta);

            Label lblTabla = Tema.Etiqueta("Tabla");
            lblTabla.Size = new Size(50, 24);
            lblTabla.Location = new Point(14, 54);
            tarjeta.Controls.Add(lblTabla);

            cboTabla = Tema.Combo(300);
            cboTabla.Location = new Point(66, 52);
            tarjeta.Controls.Add(cboTabla);

            lblNota = Tema.Nota("", 580);
            lblNota.Location = new Point(384, 56);
            tarjeta.Controls.Add(lblNota);

            Agregar("Familias", Catalogo.Familias);
            Agregar("Instituciones", Catalogo.Instituciones);
            Agregar("Donantes", Catalogo.Donantes);
            Agregar("Donaciones", Catalogo.Donaciones);
            Agregar("Entregas", Catalogo.Entregas);
            Agregar("Transferencias", Catalogo.Transferencias);
            Agregar("Bajas de inventario", Catalogo.Bajas);
            Agregar("Artículos", Catalogo.Articulos);
            Agregar("Categorías", Catalogo.Categorias);
            Agregar("Campañas", Catalogo.Campanas);
            Agregar("Emergencias", Catalogo.Emergencias);
            Agregar("Departamentos", Catalogo.Departamentos);
            Agregar("Municipios", Catalogo.Municipios);
            Agregar("Comunidades", Catalogo.Comunidades);
            Agregar("Sucursales", Catalogo.Sucursales);
            if (Sesion.EsAdministrador)
            {
                Agregar("Usuarios", Catalogo.Usuarios);
            }
            Agregar("Roles", Catalogo.Roles);
            Agregar("Niveles de prioridad", Catalogo.NivelesPrioridad);

            cboTabla.SelectedIndexChanged += delegate { MostrarTabla(); };
            Load += delegate { cboTabla.SelectedIndex = 0; };

            TerminarDiseno();
        }

        private void Agregar(string nombre, Func<Entidad> tabla)
        {
            nombres.Add(nombre);
            tablas.Add(tabla);
            cboTabla.Items.Add(nombre);
        }

        private void MostrarTabla()
        {
            if (cboTabla.SelectedIndex < 0)
            {
                return;
            }

            Entidad entidad;
            try
            {
                entidad = tablas[cboTabla.SelectedIndex]();
            }
            catch (Exception ex)
            {
                Mensaje.Error(ex);
                return;
            }

            if (tablaActual != null)
            {
                tarjeta.Controls.Remove(tablaActual);
                tablaActual.Dispose();
            }

            if (entidad.SpRegistrar == null && entidad.RegistrarEspecial == null)
            {
                lblNota.Text = "Se registran en su propio módulo; aquí se corrigen o se eliminan.";
            }
            else if (Sesion.Nivel > entidad.NivelEscribir)
            {
                lblNota.Text = "Su rol solo puede consultar esta tabla.";
            }
            else
            {
                lblNota.Text = "Doble clic en una fila para modificarla.";
            }

            tablaActual = new ControlTabla(entidad, null);
            // Se acomoda dentro de la tarjeta, que ya tiene el tamaño según la escala de la pantalla.
            int margen = 14 * DeviceDpi / 96;
            int arriba = 94 * DeviceDpi / 96;
            tablaActual.SetBounds(margen, arriba, tarjeta.Width - 2 * margen, tarjeta.Height - arriba - margen);
            tarjeta.Controls.Add(tablaActual);
            tablaActual.Recargar();
        }
    }
}
