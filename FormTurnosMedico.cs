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
    public partial class FormTurnosMedico : Form

    {
        private Medico medicoActual = null;


        public FormTurnosMedico()
        {
            InitializeComponent();
        }




        private void FormTurnosMedico_Load(object sender, EventArgs e)
        {
       
          
        }


        private void CargarTurnos()
        {
            if (medicoActual == null) return;

            // Verificar si hay turnos con datos faltantes
            foreach (var turno in DataRepository.Turnos)
            {
                if (turno.Paciente == null || turno.Medico == null)
                {
                    MessageBox.Show($"Turno con ID {turno.Id} tiene datos faltantes.", "Advertencia");
                }
            }

            dgvTurnosMedico.DataSource = DataRepository.Turnos
      .Where(t => t.Medico != null && t.Medico == medicoActual)
      .ToList();



            if (dgvTurnosMedico.Columns["Paciente"] != null)
                dgvTurnosMedico.Columns["Paciente"].Visible = false;

            if (dgvTurnosMedico.Columns["Medico"] != null)
                dgvTurnosMedico.Columns["Medico"].Visible = false;

            if (dgvTurnosMedico.Columns["DNI"] != null)
                dgvTurnosMedico.Columns["DNI"].Visible = false;

            if (dgvTurnosMedico.Columns["Matricula"] != null)
                dgvTurnosMedico.Columns["Matricula"].Visible = false;

            PintarFilasPorEstado();





            PintarFilasPorEstado();


        }
        private void PintarFilasPorEstado()
        {
            foreach (DataGridViewRow row in dgvTurnosMedico.Rows)
            {
                if (row.DataBoundItem is Turno turno)
                {
                    switch (turno.Estado)
                    {
                        case TurnoEstado.Pendiente:
                            row.DefaultCellStyle.BackColor = Color.LightYellow;
                            break;
                        case TurnoEstado.Confirmado:
                            row.DefaultCellStyle.BackColor = Color.LightGreen;
                            break;
                        case TurnoEstado.Cancelado:
                            row.DefaultCellStyle.BackColor = Color.LightCoral;
                            break;
                        case TurnoEstado.Finalizado:
                            row.DefaultCellStyle.BackColor = Color.LightGray;
                            break;
                    }
                }
            }
        }



        private void btnConfirmarTurno_Click(object sender, EventArgs e)
        {
            if (dgvTurnosMedico.CurrentRow == null) { MessageBox.Show("Seleccione un turno para confirmar.", "Atención"); return; }
            var turno = dgvTurnosMedico.CurrentRow.DataBoundItem as Turno; if (turno == null) return; turno.Estado = TurnoEstado.Confirmado; MessageBox.Show("Turno confirmado correctamente.", "Éxito"); CargarTurnos();
        }

        private void btnFinalizarTurno_Click(object sender, EventArgs e)
        {
            if (dgvTurnosMedico.CurrentRow == null)
            {
                MessageBox.Show("Seleccione un turno para finalizar.", "Atención");
                return;
            }

            var turno = dgvTurnosMedico.CurrentRow.DataBoundItem as Turno;
            if (turno == null) return;

            turno.Estado = TurnoEstado.Finalizado;
            MessageBox.Show("Turno finalizado correctamente.", "Éxito");
            CargarTurnos();
        }

        private void btnVerInforme_Click(object sender, EventArgs e)
        {
            if (dgvTurnosMedico.CurrentRow == null)
            {
                MessageBox.Show("Seleccione un turno para ver el informe.", "Atención");
                return;
            }

            var turno = dgvTurnosMedico.CurrentRow.DataBoundItem as Turno;
            if (turno == null) return;

            string informe = Microsoft.VisualBasic.Interaction.InputBox(
                "Escriba o edite el informe del turno:",
                "Informe Médico",
                turno.Informe);

            if (!string.IsNullOrWhiteSpace(informe))
            {
                turno.Informe = informe;
                MessageBox.Show("Informe guardado correctamente.", "Éxito");
            }
        }

        private void btnFicha_Click(object sender, EventArgs e)
        {
            // Verificar si hay una fila seleccionada en la grilla de turnos
            if (dgvTurnosMedico.CurrentRow == null)
            {
                MessageBox.Show("Seleccione un turno para ver la ficha médica.", "Atención");
                return;
            }

            // Obtener el turno seleccionado
            var turnoSeleccionado = dgvTurnosMedico.CurrentRow.DataBoundItem as Turno;

            if (turnoSeleccionado == null || turnoSeleccionado.Paciente == null)
            {
                MessageBox.Show("No se pudo obtener el paciente del turno seleccionado.", "Error");
                return;
            }

            // Si el paciente no tiene ficha, crear una nueva
            if (turnoSeleccionado.Paciente.Ficha == null)
                turnoSeleccionado.Paciente.Ficha = new FichaMedica();

            // Abrir la ficha médica pasando el paciente
            FichaMedicaForm ficha = new FichaMedicaForm(turnoSeleccionado.Paciente, turnoSeleccionado.Medico);
            ficha.ShowDialog();
        }

        private void dgvTurnosMedico_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void lblMedico_Click(object sender, EventArgs e)
        {

        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            double matricula = (double)NumMatricula.Value;

            medicoActual = DataRepository.Medicos
                .FirstOrDefault(m => m.matricula == matricula);

            if (medicoActual == null)
            {
                MessageBox.Show("Médico no encontrado. Verifique la matrícula.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                lblMedico.Text = "—";
               
                dgvTurnosMedico.DataSource = null;
                return;
            }

            // Mostrar datos del médico
            lblMatricula.Text = $"{medicoActual.apellido}, {medicoActual.nombre}";
            

            // Cargar sus turnos
            CargarTurnos();
        }

        private void cmbMedico_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            if (medicoActual != null)
                CargarTurnos();
        }
    }
}
    
    

