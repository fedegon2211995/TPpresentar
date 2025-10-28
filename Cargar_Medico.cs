using TPpresentar;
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
    public partial class Cargar_Medico : Form
    {
        
        public Cargar_Medico()
        {
            InitializeComponent();


            CargarPlanilla();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

       

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            Medico med = new Medico
            {

                matricula = (double)nMatricula.Value,
                nombre = txtNombre.Text,
                apellido = txtApellido.Text,
                especialidad = cmbEspecialidad.Text,
                email = txtEmail.Text,
                telefono = (double)nTelefono.Value
            };

            DataRepository.Medicos.Add(med);

            DataRepository.GuardarMedicos();

            CargarPlanilla();
            LimpiarCampos();
           

        }

        private void CargarPlanilla()
        {
            dgvMedico.DataSource = null;
            dgvMedico.DataSource = DataRepository.Medicos;
        }

        private void LimpiarCampos()
        {
            nMatricula.Value = 0;
            txtNombre.Clear();
            txtApellido.Clear();
            txtEmail.Clear();
            cmbEspecialidad.SelectedIndex = -1;
            nTelefono.Value = 0;

        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (DataRepository.Medicos.Count == 0)
            {
                MessageBox.Show("No hay Médicos para eliminar.", "Atención");
                return;
            }

            if (dgvMedico.CurrentCell != null)
            {
                int i = dgvMedico.CurrentCell.RowIndex;

                if (i >= 0 && i < DataRepository.Medicos.Count)
                {
                    DataRepository.Medicos.RemoveAt(i);

                    

                    DataRepository.GuardarMedicos();

                    CargarPlanilla();
                }
                else
                {
                    MessageBox.Show("Selección inválida.", "Error");
                }
            }
            else
            {
                MessageBox.Show("Seleccione un Médico para eliminar.", "Error");
            }
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (dgvMedico.CurrentCell == null)
            {
                MessageBox.Show("Seleccione un médico para modificar.", "Atención");
                return;
            }

            int i = dgvMedico.CurrentCell.RowIndex;
            if (i < 0 || i >= DataRepository.Medicos.Count)
            {
                MessageBox.Show("Selección inválida.", "Error");
                return;
            }

            var medico = DataRepository.Medicos[i];

           
            if (nMatricula.Value > 0)
                medico.matricula = (double)nMatricula.Value;

            if (!string.IsNullOrWhiteSpace(txtNombre.Text))
                medico.nombre = txtNombre.Text;

            if (!string.IsNullOrWhiteSpace(txtApellido.Text))
                medico.apellido = txtApellido.Text;

            if (!string.IsNullOrWhiteSpace(cmbEspecialidad.Text))
                medico.especialidad = cmbEspecialidad.Text;

            if (nTelefono.Value > 0)
                medico.telefono = (double)nTelefono.Value;

            if (!string.IsNullOrWhiteSpace(txtEmail.Text))
                medico.email = txtEmail.Text;

            

            DataRepository.GuardarMedicos();
            CargarPlanilla();
            LimpiarCampos();

            MessageBox.Show("Médico modificado con éxito.", "Éxito");
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void Cargar_Medico_Load(object sender, EventArgs e)
        {

        }
    }
    
}
