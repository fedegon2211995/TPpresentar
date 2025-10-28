using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TPpresentar.Clases;

namespace TPpresentar
{
    public partial class FichaMedicaForm : Form
    {
        private Paciente paciente;
        private Medico medico;
        private BindingList<Consulta> consultasBind;

        private bool soloLectura;

        // ESTE ES EL CONSTRUCTOR
        public FichaMedicaForm(Paciente p, Medico m, bool soloLectura = false)
        {
            InitializeComponent();
            dgvConsultas.DataError += DgvConsultas_DataError;
            dgvConsultas.RowEnter += dgvConsultas_RowEnter;

            if (p == null) throw new ArgumentNullException(nameof(p));
            paciente = p;
            medico = m;
            this.soloLectura = soloLectura; // MODO SOLO LECTURA PARA EL ADMINISTRATIVO

            lblPaciente.Text = $"{paciente.apellido}, {paciente.nombre} (DNI: {paciente.dni})";
            lblMedico.Text = medico != null ? medico.nombre : "Administrativo";



            if (paciente.Ficha == null) paciente.Ficha = new FichaMedica();
            consultasBind = new BindingList<Consulta>(paciente.Ficha.Consultas);
            dgvConsultas.AutoGenerateColumns = true;
            dgvConsultas.DataSource = consultasBind;

            // Configurar controles según modo de solo lectura
            ConfigurarSoloLectura();

            ActualizarBotones();
        }
        private void ActualizarBotones()
        {
            bool tieneSeleccion = dgvConsultas.CurrentRow != null;
            btnModificarConsulta.Enabled = tieneSeleccion;
            btnEliminarConsulta.Enabled = tieneSeleccion;
        }

        private void ConfigurarSoloLectura()
        {
            if (soloLectura)
            {
                // Bloquear edición de campos
                dtpFecha.Enabled = false;
                txtDiagnostico.ReadOnly = true;
                txtPrescripcion.ReadOnly = true;
                txtObservaciones.ReadOnly = true;

                // Ocultar botones de acción
                btnAgregarConsulta.Visible = false;
                btnModificarConsulta.Visible = false;
                btnEliminarConsulta.Visible = false;
                btnGuardarFicha.Visible = false;
            }
        }



        private void FichaMedicaForm_Load(object sender, EventArgs e)
        {

        }
 

        private void btnAgregarConsulta_Click(object sender, EventArgs e)
        {
            try
            {
                var c = new Consulta
                {
                    Fecha = dtpFecha.Value,
                    Diagnostico = txtDiagnostico.Text,
                    Prescripcion = txtPrescripcion.Text,
                    Observaciones = txtObservaciones.Text,
                     Medico = lblMedico.Text
                };

                // Asegurar que la ficha y lista no sean nulas
                if (paciente.Ficha == null)
                    paciente.Ficha = new FichaMedica();
                if (paciente.Ficha.Consultas == null)
                    paciente.Ficha.Consultas = new List<Consulta>();

                // Agregar directamente a la lista principal
                paciente.Ficha.Consultas.Add(c);

                // Refrescar visualmente
                consultasBind.ResetBindings();

                // Guardar en archivo
                DataRepository.GuardarPacientes();

                MessageBox.Show("Consulta agregada correctamente.", "Éxito");
                LimpiarCamposConsulta();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al agregar consulta: " + ex.Message, "Error");
            }
        }

        private void LimpiarCamposConsulta()
        {
            dtpFecha.Value = DateTime.Now;
            txtDiagnostico.Clear();
            txtPrescripcion.Clear();
            txtObservaciones.Clear();
        }

        private void btnModificarConsulta_Click(object sender, EventArgs e)
        {
            var sel = dgvConsultas.CurrentRow?.DataBoundItem as Consulta;
            if (sel == null)
            {
                MessageBox.Show("No hay ninguna consulta seleccionada para modificar.", "Advertencia");
                return;
            }

            // Validar campos antes de modificar
            if (string.IsNullOrWhiteSpace(txtDiagnostico.Text))
            {
                MessageBox.Show("El diagnóstico no puede estar vacío.", "Advertencia");
                return;
            }

            // Actualizar campos
            sel.Fecha = dtpFecha.Value;
            sel.Diagnostico = txtDiagnostico.Text;
            sel.Prescripcion = txtPrescripcion.Text;
            sel.Observaciones = txtObservaciones.Text;

            // Refrescar visualmente
            consultasBind.ResetBindings(); // Refresca correctamente el BindingList
            dgvConsultas.ClearSelection();
            ActualizarBotones();

            // Guardar cambios
            DataRepository.GuardarPacientes();

            MessageBox.Show("Consulta modificada correctamente.", "Éxito");




        }

        private void btnEliminarConsulta_Click(object sender, EventArgs e)
        {
            if (dgvConsultas.CurrentRow == null)
            {
                MessageBox.Show("No hay ninguna consulta seleccionada para eliminar.", "Aviso");
                return;
            }

            var sel = dgvConsultas.CurrentRow.DataBoundItem as Consulta;
            if (sel == null)
            {
                MessageBox.Show("No se pudo obtener la consulta seleccionada.", "Error");
                return;
            }

            var r = MessageBox.Show("¿Confirma eliminar esta consulta?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (r != DialogResult.Yes) return;

            try
            {
                // Eliminar del modelo
              
                    consultasBind.Remove(sel);

                // Refrescar visualmente
                consultasBind.ResetBindings();
                dgvConsultas.ClearSelection();
                ActualizarBotones();

                // Guardar cambios
                DataRepository.GuardarPacientes();

                MessageBox.Show("Consulta eliminada correctamente.", "Éxito");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar la consulta:\n" + ex.Message, "Error");
            }





        }

        private void dgvConsultas_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            var sel = dgvConsultas.CurrentRow?.DataBoundItem as Consulta;
            if (sel == null)
            {
                // limpiar campos
                dtpFecha.Value = DateTime.Now;
                
                txtDiagnostico.Clear();
                txtPrescripcion.Clear();
                txtObservaciones.Clear();
                ActualizarBotones();
                return;
            }

            // cargar en controles para editar
            dtpFecha.Value = sel.Fecha;
            
            txtDiagnostico.Text = sel.Diagnostico;
            txtPrescripcion.Text = sel.Prescripcion;
            txtObservaciones.Text = sel.Observaciones;

            ActualizarBotones();
        }

        private void dgvConsultas_RowEnter(object sender, DataGridViewCellEventArgs e)
        {
            ActualizarBotones();
        }
        private void btnGuardarFicha_Click(object sender, EventArgs e)
        {
            if (paciente.Ficha == null || paciente.Ficha.Consultas == null || paciente.Ficha.Consultas.Count == 0)
            {
                MessageBox.Show("No hay consultas para guardar.", "Advertencia");
                return;
            }

            try
            {
                DataRepository.GuardarPacientes();
                MessageBox.Show("Ficha guardada correctamente.", "Éxito");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar la ficha:\n" + ex.Message, "Error");
            }


        }

        private void DgvConsultas_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            // Evita que aparezca el cuadro de error predeterminado
            e.ThrowException = false;
        }

        private void lblPaciente_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
