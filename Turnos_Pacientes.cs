using PdfSharp.Drawing;
using PdfSharp.Pdf;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TPpresentar.Clases;


namespace TPpresentar
{
    public partial class Turnos_Pacientes : Form
    {
        private Paciente pacienteActual = null;
        private Turno turnoSeleccionado = null;
        private Medico medicoActual = null;

        public Turnos_Pacientes()
        {
            InitializeComponent();
            groupGestion.Enabled = false;

            dgvTurnos.AutoGenerateColumns = true;
            dgvTurnos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            dgvTurnos.AllowUserToAddRows = false;

          
        }

        private void lblNombrePaciente_Load(object sender, EventArgs e)
        {

        }

        private void btnBuscarPaciente_Click(object sender, EventArgs e)
        {
            double dni = (double)nDNI.Value;
            pacienteActual = DataRepository.Pacientes.FirstOrDefault(p => p.dni == dni);

            if (pacienteActual == null)
            {
                MessageBox.Show("Paciente no encontrado. Verifique el DNI.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                lblNombrePaciente.Text = "—";
                groupGestion.Enabled = false;
                dgvTurnos.DataSource = null;
                return;
            }

            lblNombrePaciente.Text = $"{pacienteActual.apellido}, {pacienteActual.nombre}";
            groupGestion.Enabled = true;
            CargarMedicos();
            CargarTurnosPaciente();
            LimpiarCampos();
        }

        private void CargarMedicos()
        {
            cmbMedico.DataSource = null;

            if (DataRepository.Medicos == null || DataRepository.Medicos.Count == 0)
            {
                MessageBox.Show("No hay médicos cargados en el sistema.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Elegimos el DisplayMember de forma segura usando reflexión (para adaptarnos a la propiedad que tengas)
            var primerMed = DataRepository.Medicos.First();
            var propiedades = primerMed.GetType().GetProperties().Select(p => p.Name).ToList();

            string display = propiedades.Contains("MatriculaYNombre") ? "MatriculaYNombre"
                            : propiedades.Contains("NombreCompleto") ? "NombreCompleto"
                            : "Nombre";

            string value = propiedades.Contains("Matricula") ? "Matricula" : "Nombre";

            cmbMedico.DisplayMember = display;
            cmbMedico.ValueMember = value;
            cmbMedico.DataSource = DataRepository.Medicos;
            cmbMedico.SelectedIndex = -1;
        }

        private void CargarTurnosPaciente()
        {
            if (pacienteActual == null)
            {
                dgvTurnos.DataSource = null;
                return;
            }

            var turnos = DataRepository.Turnos
                          .Where(t => t.Paciente != null && t.Paciente.dni == pacienteActual.dni)
                          .ToList();

            dgvTurnos.AutoGenerateColumns = false;
            dgvTurnos.Columns.Clear();

            dgvTurnos.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Paciente",
                DataPropertyName = "PacienteNombre",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });

            dgvTurnos.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "DNI",
                DataPropertyName = "PacienteDNI",
                Width = 100
            });

            dgvTurnos.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Médico",
                DataPropertyName = "MedicoNombre",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });

            dgvTurnos.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Especialidad",
                DataPropertyName = "Especialidad",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });

            dgvTurnos.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Fecha y Hora",
                DataPropertyName = "FechaHora",
                DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy HH:mm" }
            });

            dgvTurnos.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Estado",
                DataPropertyName = "Estado"
            });

            dgvTurnos.DataSource = turnos;


        }


        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void btnSolicitarTurno_Click(object sender, EventArgs e)
        {
            if (pacienteActual == null)
            {
                MessageBox.Show("Busque un paciente primero.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbMedico.SelectedItem == null)
            {
                MessageBox.Show("Seleccione un médico.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Validar fecha/hora futura
            DateTime fecha = dtpFechaHora.Value;
            if (fecha <= DateTime.Now.AddMinutes(-1))
            {
                MessageBox.Show("Seleccione una fecha y hora futura.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var medico = (Medico)cmbMedico.SelectedItem;

            // Evitar solapamiento: mismo médico y misma fecha/hora (no CANCELADO)
            bool ocupado = DataRepository.Turnos.Any(t =>
                t.Medico != null &&
                t.Medico.matricula == medico.matricula &&
                t.FechaHora == fecha &&
                t.Estado != TurnoEstado.Cancelado);

            if (ocupado)
            {
                MessageBox.Show("El médico ya tiene un turno en esa fecha/hora. Elegí otro horario.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Crear nuevo turno
            int nuevoId = DataRepository.Turnos.Count > 0 ? DataRepository.Turnos.Max(t => t.Id) + 1 : 1;

            var turno = new Turno
            {
                Id = nuevoId,
                Paciente = pacienteActual,
                Medico = medico,
                Especialidad = medico.especialidad,
                FechaHora = fecha,
                Estado = TurnoEstado.Pendiente
            };

            DataRepository.Turnos.Add(turno);
            CargarTurnosPaciente();
            LimpiarCampos();

            MessageBox.Show("Turno solicitado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnCancelarTurno_Click(object sender, EventArgs e)
        {
            if (dgvTurnos.CurrentRow == null)
            {
                MessageBox.Show("Seleccione un turno para cancelar.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var turno = dgvTurnos.CurrentRow.DataBoundItem as Turno;
            if (turno == null)
            {
                MessageBox.Show("Selección inválida.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (turno.Estado == TurnoEstado.Cancelado)
            {
                MessageBox.Show("El turno ya está cancelado.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var r = MessageBox.Show("¿Confirma cancelar este turno?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (r == DialogResult.Yes)
            {
                // Cambiamos estado a Cancelado (no lo borramos para mantener historial)
                // Si preferís borrarlo, podés usar DataRepository.Turnos.Remove(turno);
                var t = DataRepository.Turnos.FirstOrDefault(x => x.Id == turno.Id);
                if (t != null)
                {
                    t.Estado = TurnoEstado.Cancelado;
                }

                CargarTurnosPaciente();
                MessageBox.Show("Turno cancelado.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void dgvTurnos_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            turnoSeleccionado = dgvTurnos.Rows[e.RowIndex].DataBoundItem as Turno;
            if (turnoSeleccionado == null) return;

            // Seleccionamos el médico correspondiente en el combo (buscar por matrícula)
            if (turnoSeleccionado.Medico != null)
            {
                var med = DataRepository.Medicos.FirstOrDefault(m => m.matricula == turnoSeleccionado.Medico.matricula);
                if (med != null) cmbMedico.SelectedItem = med;
            }

            // Cargamos la fecha/hora
            try { dtpFechaHora.Value = turnoSeleccionado.FechaHora; } catch { dtpFechaHora.Value = DateTime.Now; }
        }

            private void LimpiarCampos()
        {
            cmbMedico.SelectedIndex = -1;
            dtpFechaHora.Value = DateTime.Now;
            turnoSeleccionado = null;
        }


        // Helper: crea un XFont usando reflexión (compatible con XFontStyle o XFontStyleEx)
        private XFont CreateXFont(string familyName, double pointSize, string styleName = "Regular")
        {
            Type xfontType = typeof(XFont);
            Assembly pdfAsm = xfontType.Assembly;

            // Detectar si existe XFontStyleEx (nueva) o XFontStyle (vieja)
            Type styleEnumType = pdfAsm.GetType("PdfSharp.Drawing.XFontStyleEx")
                                 ?? pdfAsm.GetType("PdfSharp.Drawing.XFontStyle");

            object styleEnumValue = null;
            if (styleEnumType != null)
            {
                try
                {
                    // Intentar parsear por nombre (ej: "Bold", "Regular")
                    styleEnumValue = Enum.Parse(styleEnumType, styleName);
                }
                catch
                {
                    // Si falla, usar 0 como fallback (usualmente Regular)
                    styleEnumValue = Enum.ToObject(styleEnumType, 0);
                }
            }

            // Buscar un constructor de XFont con firma (string, XUnit, enum) o (string, double, enum)
            ConstructorInfo ctor = xfontType.GetConstructors(BindingFlags.Public | BindingFlags.Instance)
                .FirstOrDefault(c =>
                {
                    var ps = c.GetParameters();
                    return ps.Length >= 3 &&
                           ps[0].ParameterType == typeof(string) &&
                           (ps[1].ParameterType == typeof(XUnit) || ps[1].ParameterType == typeof(double)) &&
                           ps[2].ParameterType.IsEnum;
                });

            if (ctor != null && styleEnumValue != null)
            {
                var ps = ctor.GetParameters();
                // Si el segundo parámetro es XUnit, pasamos XUnit.FromPoint(...)
                if (ps[1].ParameterType == typeof(XUnit))
                {
                    return (XFont)ctor.Invoke(new object[] { familyName, XUnit.FromPoint(pointSize), styleEnumValue });
                }
                else // si acepta double
                {
                    return (XFont)ctor.Invoke(new object[] { familyName, pointSize, styleEnumValue });
                }
            }

            // Fallback: buscar constructor (string, XUnit)
            ConstructorInfo ctor2 = xfontType.GetConstructors(BindingFlags.Public | BindingFlags.Instance)
                .FirstOrDefault(c =>
                {
                    var ps = c.GetParameters();
                    return ps.Length == 2 && ps[0].ParameterType == typeof(string) && ps[1].ParameterType == typeof(XUnit);
                });

            if (ctor2 != null)
            {
                return (XFont)ctor2.Invoke(new object[] { familyName, XUnit.FromPoint(pointSize) });
            }

            // Último recurso: usar el constructor público simple (si existe)
            try
            {
                return new XFont(familyName, XUnit.FromPoint(pointSize).Point);
            }
            catch
            {
                // Si todo falla, lanza excepción informativa
                throw new InvalidOperationException("No se pudo construir XFont con la versión actual de PdfSharp.");
            }
        }


        private void GenerarComprobantePDF(Turno turno)
        {

            try
            {
                string carpeta = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "ComprobantesTurnos");
                if (!Directory.Exists(carpeta))
                    Directory.CreateDirectory(carpeta);

                string nombreArchivo = $"Comprobante_Turno_{turno.Id}_{DateTime.Now:yyyyMMdd_HHmmss}.pdf";
                string rutaArchivo = Path.Combine(carpeta, nombreArchivo);

                PdfDocument doc = new PdfDocument();
                doc.Info.Title = "Comprobante de Turno Médico";

                PdfPage page = doc.AddPage();
                XGraphics gfx = XGraphics.FromPdfPage(page);

                XFont fontTitulo = new XFont("Times New Roman", 16, XFontStyleEx.Bold);
                XFont fontTexto = new XFont("Times New Roman", 12, XFontStyleEx.Regular);

                // Encabezado
                gfx.DrawString("Comprobante de Turno Médico", fontTitulo, XBrushes.DarkBlue,
                    new XRect(0, 30, page.Width.Point, 30), XStringFormats.TopCenter);

                double y = 100;
                gfx.DrawString($"Paciente: {turno.PacienteNombre}", fontTexto, XBrushes.Black,
                    new XRect(40, y, page.Width.Point - 80, 20), XStringFormats.TopLeft);

                gfx.DrawString($"Médico: {turno.MedicoNombre}", fontTexto, XBrushes.Black,
                    new XRect(40, y, page.Width.Point - 80, 20), XStringFormats.TopLeft); y += 25;

                gfx.DrawString($"Especialidad: {turno.Especialidad}", fontTexto, XBrushes.Black,
                    new XRect(40, y, page.Width.Point - 80, 20), XStringFormats.TopLeft); y += 25;

                gfx.DrawString($"Fecha y hora: {turno.FechaHora:dd/MM/yyyy HH:mm}", fontTexto, XBrushes.Black,
                    new XRect(40, y, page.Width.Point - 80, 20), XStringFormats.TopLeft); y += 25;

                gfx.DrawString($"Estado: {turno.Estado}", fontTexto, XBrushes.Black,
                    new XRect(40, y, page.Width.Point - 80, 20), XStringFormats.TopLeft); y += 40;

                gfx.DrawString("¡Gracias por confiar en nuestro servicio médico!", fontTexto, XBrushes.DarkGray,
                    new XRect(0, y + 40, page.Width.Point, 20), XStringFormats.TopCenter);

                doc.Save(rutaArchivo);
                doc.Close();

                try
                {
                    Process.Start(new ProcessStartInfo(rutaArchivo) { UseShellExecute = true });
                }
                catch
                {
                    MessageBox.Show($"Comprobante guardado en:\n{rutaArchivo}", "Comprobante generado");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al generar el comprobante:\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void btnImprimirComprobante_Click(object sender, EventArgs e)
        {
            if (dgvTurnos.CurrentRow == null)
            {
                MessageBox.Show("Seleccione un turno para imprimir.", "Atención");
                return;
            }

            Turno turno = dgvTurnos.CurrentRow.DataBoundItem as Turno;
            if (turno == null)
            {
                MessageBox.Show("Turno inválido.", "Error");
                return;
            }

            try
            {
                string carpeta = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "ComprobantesTurnos");
                if (!Directory.Exists(carpeta))
                    Directory.CreateDirectory(carpeta);

                string nombreArchivo = $"Comprobante_Turno_{turno.Id}_{DateTime.Now:yyyyMMdd_HHmmss}.pdf";
                string rutaArchivo = Path.Combine(carpeta, nombreArchivo);

                PdfDocument doc = new PdfDocument();
                doc.Info.Title = "Comprobante de Turno Médico";

                PdfPage page = doc.AddPage();
                XGraphics gfx = XGraphics.FromPdfPage(page);

                // Fuentes usando XFontStyleEx
                XFont fontTitulo = new XFont("Times New Roman", 16, XFontStyleEx.Bold);
                XFont fontTexto = new XFont("Times New Roman", 12, XFontStyleEx.Regular);

                // Encabezado
                gfx.DrawString("Comprobante de Turno Médico", fontTitulo, XBrushes.DarkBlue,
                    new XRect(0, 30, page.Width.Point, 30), XStringFormats.TopCenter);

                double y = 100;
                gfx.DrawString($"Paciente: {turno.PacienteNombre}", fontTexto, XBrushes.Black,
                    new XRect(40, y, page.Width.Point - 80, 20), XStringFormats.TopLeft);
                y += 25;

                gfx.DrawString($"Médico: {turno.MedicoNombre}", fontTexto, XBrushes.Black,
                    new XRect(40, y, page.Width.Point - 80, 20), XStringFormats.TopLeft);
                y += 25;

                gfx.DrawString($"Especialidad: {turno.Especialidad}", fontTexto, XBrushes.Black,
                    new XRect(40, y, page.Width.Point - 80, 20), XStringFormats.TopLeft);
                y += 25;

                gfx.DrawString($"Fecha y hora: {turno.FechaHora:dd/MM/yyyy HH:mm}", fontTexto, XBrushes.Black,
                    new XRect(40, y, page.Width.Point - 80, 20), XStringFormats.TopLeft);
                y += 25;

                gfx.DrawString($"Estado: {turno.Estado}", fontTexto, XBrushes.Black,
                    new XRect(40, y, page.Width.Point - 80, 20), XStringFormats.TopLeft);
                y += 40;

                gfx.DrawString("¡Gracias por confiar en nuestro servicio médico!", fontTexto, XBrushes.DarkGray,
                    new XRect(0, y + 40, page.Width.Point, 20), XStringFormats.TopCenter);

                doc.Save(rutaArchivo);
                doc.Close();

                MessageBox.Show($"Comprobante generado correctamente en:\n{rutaArchivo}", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                try
                {
                    Process.Start(new ProcessStartInfo(rutaArchivo) { UseShellExecute = true });
                }
                catch
                {
                    MessageBox.Show($"No se pudo abrir el archivo automáticamente. Puede abrirlo desde:\n{rutaArchivo}", "Atención");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al generar el comprobante:\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void nDNI_ValueChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            SolicitudRegistroForm formregistro = new SolicitudRegistroForm();
            formregistro.Show();
        }
    }
}
