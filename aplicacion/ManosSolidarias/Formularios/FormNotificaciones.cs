using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace ManosSolidarias
{
    public class FormNotificaciones : Form
    {
        public string ModuloElegido;
        // Tarea exacta a la que lleva la notificación elegida (por ejemplo "Vencidos"); puede ser null.
        public string TareaElegida;

        private static readonly Font FuenteUrgente = new Font("Segoe UI Semibold", 9.5F);
        private DataGridView dgvNotificaciones;
        private Button btnIr;

        public FormNotificaciones(DataTable notificaciones)
        {
            SuspendLayout();
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            Text = "Manos Solidarias - Notificaciones";
            ClientSize = new Size(900, 470);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            BackColor = Tema.Crema;
            Font = Tema.Fuente;

            Label titulo = Tema.Titulo("Hola, " + Sesion.NombreCompleto);
            titulo.Font = Tema.FuenteSubtitulo;
            titulo.Location = new Point(20, 16);
            Controls.Add(titulo);

            Label subtitulo = Tema.Nota(TextoSegunNivel(notificaciones.Rows.Count), 860);
            subtitulo.Font = Tema.Fuente;
            subtitulo.Size = new Size(860, 44);
            subtitulo.Location = new Point(20, 46);
            Controls.Add(subtitulo);

            // Franja de alerta: roja si hay avisos de importancia Alta, verde si no hay ninguno urgente.
            int urgentes = 0;
            foreach (DataRow fila in notificaciones.Rows)
            {
                if (fila["Importancia"].ToString() == "Alta")
                {
                    urgentes++;
                }
            }
            if (notificaciones.Rows.Count > 0)
            {
                Controls.Add(FranjaDeAlerta(urgentes));
            }

            dgvNotificaciones = Tema.Grilla();
            dgvNotificaciones.Location = new Point(20, 142);
            dgvNotificaciones.Size = new Size(860, 256);
            dgvNotificaciones.CellFormatting += ResaltarUrgentes;
            dgvNotificaciones.AutoGenerateColumns = false;
            dgvNotificaciones.ScrollBars = ScrollBars.Vertical;
            AgregarColumna("Importancia", 20);
            AgregarColumna("Notificación", 110);
            AgregarColumna("Cantidad", 14);
            AgregarColumna("Módulo", 22);
            dgvNotificaciones.CellDoubleClick += delegate (object s, DataGridViewCellEventArgs e) { if (e.RowIndex >= 0) IrAlModulo(null, null); };
            Controls.Add(dgvNotificaciones);
            dgvNotificaciones.DataSource = notificaciones;

            btnIr = Tema.BotonPrincipal("Ir a la tarea", 180);
            btnIr.Location = new Point(560, 414);
            btnIr.Click += IrAlModulo;
            btnIr.Enabled = notificaciones.Rows.Count > 0;
            Controls.Add(btnIr);

            Button btnCerrar = Tema.BotonSecundario("Cerrar", 130);
            btnCerrar.Location = new Point(750, 414);
            btnCerrar.DialogResult = DialogResult.Cancel;
            Controls.Add(btnCerrar);

            CancelButton = btnCerrar;

            ResumeLayout(false);
            PerformLayout();
        }

        public static DataTable Cargar()
        {
            DataTable lista = new DataTable();
            lista.Columns.Add("Importancia", typeof(string));
            lista.Columns.Add("Notificación", typeof(string));
            lista.Columns.Add("Cantidad", typeof(int));
            lista.Columns.Add("Módulo", typeof(string));

            DataSet resultados = BaseDatos.ConsultarVarios("sp_NotificacionesUsuario", BaseDatos.Entero("@IdUsuario", Sesion.IdUsuario));
            foreach (DataTable tabla in resultados.Tables)
            {
                foreach (DataRow fila in tabla.Rows)
                {
                    int cantidad = Convert.ToInt32(fila["Cantidad"]);
                    if (cantidad > 0)
                    {
                        lista.Rows.Add(fila["Importancia"].ToString(), fila["Notificación"].ToString(), cantidad, fila["Módulo"].ToString());
                    }
                }
            }

            // Primero lo más importante: Alta, después Media y al final Información.
            DataTable ordenada = lista.Clone();
            string[] orden = { "Alta", "Media", "Información" };
            foreach (string nivel in orden)
            {
                foreach (DataRow fila in lista.Rows)
                {
                    if (fila["Importancia"].ToString() == nivel)
                    {
                        ordenada.ImportRow(fila);
                    }
                }
            }
            foreach (DataRow fila in lista.Rows)
            {
                if (Array.IndexOf(orden, fila["Importancia"].ToString()) < 0)
                {
                    ordenada.ImportRow(fila);
                }
            }
            return ordenada;
        }

        // Traduce una notificación a la tarea exacta del módulo (pestaña, filtro o fila que hay que atender).
        public static string TareaDe(string modulo, string notificacion)
        {
            string texto = notificacion.ToLower();
            if (texto.Contains("sin ayuda"))
            {
                return modulo == "Reportes" ? "FamiliasPais" : "PorAtender";
            }
            if (texto.Contains("vencen en"))
            {
                return "PorVencer15";
            }
            if (texto.Contains("vencidos"))
            {
                return "Vencidos";
            }
            if (texto.Contains("stock"))
            {
                return "Stock";
            }
            if (texto.Contains("debe confirmar"))
            {
                return "PorRecibir";
            }
            if (texto.Contains("esperan su respuesta"))
            {
                return "PorResponder";
            }
            if (texto.Contains("entregas que usted"))
            {
                return "EntregasHoy";
            }
            if (texto.Contains("acciones registradas hoy"))
            {
                return "Hoy";
            }
            if (texto.Contains("emergencias activas"))
            {
                return "Emergencias";
            }
            return null;
        }

        private static Panel FranjaDeAlerta(int urgentes)
        {
            bool hayUrgentes = urgentes > 0;
            Color fondo = hayUrgentes ? Tema.Rojo : Tema.VerdeClaro;
            Color texto = hayUrgentes ? Color.White : Tema.Verde;

            Panel franja = new Panel();
            franja.BackColor = fondo;
            franja.Location = new Point(20, 96);
            franja.Size = new Size(860, 38);
            Tema.Redondear(franja, 8);

            Label icono = new Label();
            icono.Text = hayUrgentes ? "\uE7BA" : "\uE73E";
            icono.Font = Tema.FuenteIconosGrande;
            icono.ForeColor = texto;
            icono.BackColor = fondo;
            icono.TextAlign = ContentAlignment.MiddleCenter;
            icono.Location = new Point(8, 2);
            icono.Size = new Size(36, 34);
            franja.Controls.Add(icono);

            Label mensaje = new Label();
            if (hayUrgentes)
            {
                mensaje.Text = urgentes == 1
                    ? "Tiene 1 alerta de importancia ALTA que necesita atención hoy."
                    : "Tiene " + urgentes + " alertas de importancia ALTA que necesitan atención hoy.";
            }
            else
            {
                mensaje.Text = "No hay alertas urgentes. Los avisos de abajo pueden atenderse durante el día.";
            }
            mensaje.Font = Tema.FuenteNegrita;
            mensaje.ForeColor = texto;
            mensaje.BackColor = fondo;
            mensaje.TextAlign = ContentAlignment.MiddleLeft;
            mensaje.Location = new Point(48, 2);
            mensaje.Size = new Size(800, 34);
            franja.Controls.Add(mensaje);
            return franja;
        }

        // Las filas de importancia Alta van con fondo rosado y letra en negrita.
        private void ResaltarUrgentes(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || !dgvNotificaciones.Columns.Contains("Importancia"))
            {
                return;
            }
            object importancia = dgvNotificaciones.Rows[e.RowIndex].Cells["Importancia"].Value;
            if (importancia != null && importancia.ToString() == "Alta")
            {
                e.CellStyle.BackColor = Color.FromArgb(255, 238, 240);
                e.CellStyle.Font = FuenteUrgente;
            }
        }

        private static string TextoSegunNivel(int total)
        {
            string alcance;
            if (Sesion.EsAdministrador)
            {
                alcance = "Como Administrador ve los avisos de todo el país y de su sucursal.";
            }
            else if (Sesion.EsSupervisorOSuperior)
            {
                alcance = "Como Supervisor ve los avisos que necesitan su autorización en " + Sesion.Sucursal + ".";
            }
            else
            {
                alcance = "Como Empleado ve los avisos de su trabajo diario en " + Sesion.Sucursal + ".";
            }

            if (total == 0)
            {
                return alcance + " Por ahora no hay nada pendiente.";
            }
            return alcance + " Tiene " + total + " aviso(s). Haga doble clic en uno para ir directamente a la tarea.";
        }

        private void AgregarColumna(string nombre, float peso)
        {
            DataGridViewTextBoxColumn columna = new DataGridViewTextBoxColumn();
            columna.Name = nombre;
            columna.HeaderText = nombre;
            columna.DataPropertyName = nombre;
            columna.FillWeight = peso;
            dgvNotificaciones.Columns.Add(columna);
        }

        private void IrAlModulo(object sender, EventArgs e)
        {
            object modulo = Tema.ValorFila(dgvNotificaciones, "Módulo");
            if (modulo == null)
            {
                Mensaje.Aviso("Seleccione una notificación.");
                return;
            }
            ModuloElegido = modulo.ToString();
            object notificacion = Tema.ValorFila(dgvNotificaciones, "Notificación");
            TareaElegida = notificacion == null ? null : TareaDe(ModuloElegido, notificacion.ToString());
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
