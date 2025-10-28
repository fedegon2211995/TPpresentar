using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.Remoting.Contexts;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TPpresentar.Clases;

namespace TPpresentar
{
    public partial class CargarP : Form
    {
        private Medico medicoActual;

        public CargarP()
        {
            InitializeComponent();
            CargarPlanilla();
            CargarSolicitudes();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (DataRepository.Pacientes.Count == 0)
            {
                MessageBox.Show("No hay pacientes para eliminar.", "Atención");
                return;
            }

            if (dgvPaciente.CurrentCell != null)
            {
                int i = dgvPaciente.CurrentCell.RowIndex;

                if (i >= 0 && i < DataRepository.Pacientes.Count)
                {
                    DataRepository.Pacientes.RemoveAt(i);

                    
                    DataRepository.GuardarPacientes();

                    
                    dgvPaciente.DataSource = null;
                    dgvPaciente.DataSource = DataRepository.Pacientes;

                    MessageBox.Show("Paciente eliminado correctamente.", "Éxito");
                }
                else
                {
                    MessageBox.Show("Selección inválida.", "Error");
                }
            }
            else
            {
                MessageBox.Show("Seleccione un paciente para eliminar.", "Error");
            }
        }

        private void CargarP_Load(object sender, EventArgs e)
        {

        }

        private void CargarSolicitudes()
        {
            dgvSolicitudes.DataSource = null;
            dgvSolicitudes.DataSource = DataRepository.Solicitudes;
        }



        private void brnG_Click(object sender, EventArgs e)
        {
            Paciente pac = new Paciente
            {
                dni = (double)nDNI.Value,
                nombre = txtNombre.Text,
                apellido = txtApellido.Text,
                edad = (double)nEdad.Value,
                telefono = (double)nTelefono.Value,
                email = txtCorreo.Text
            };

            if (!Utilidades.Verificar_Edad(pac.edad))
                return;

            if (!Utilidades.Verificar_DNI(pac.dni))
                return;

            if (!Utilidades.Verificar_Telefono(pac.telefono))
                return;

            DataRepository.Pacientes.Add(pac);
            DataRepository.GuardarPacientes();

            LimpiarCampos();
            CargarPlanilla();
        }

        private void CargarPlanilla() 
        { 
            dgvPaciente.DataSource = null;
            dgvPaciente.DataSource = DataRepository.Pacientes;
        }
        private void LimpiarCampos()
        {
            nDNI.Value = 0;
            txtNombre.Clear();
            txtApellido.Clear();
            nEdad.Value = 0;
            nTelefono.Value = 0;
            txtCorreo.Clear();

        }

        private void btnM_Click(object sender, EventArgs e)
        {
           
       
            if (dgvPaciente.CurrentCell == null)
            {
                MessageBox.Show("Seleccione un paciente para modificar.", "Atención");
                return;
            }

            int i = dgvPaciente.CurrentCell.RowIndex;

            if (i < 0 || i >= DataRepository.Pacientes.Count)
            {
                MessageBox.Show("Selección inválida.", "Error");
                return;
            }

            double dni = (double)nDNI.Value;
            double edad = (double)nEdad.Value;
            double telefono = (double)nTelefono.Value;

            DataRepository.Pacientes[i].dni = dni;
            DataRepository.Pacientes[i].nombre = txtNombre.Text;
            DataRepository.Pacientes[i].apellido = txtApellido.Text;
            DataRepository.Pacientes[i].edad = edad;
            DataRepository.Pacientes[i].telefono = telefono;
            DataRepository.Pacientes[i].email = txtCorreo.Text;

            CargarPlanilla();
            LimpiarCampos();

            MessageBox.Show("Paciente modificado con éxito.", "Éxito");
        }

        private void dgvPaciente_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnFichaMedica_Click(object sender, EventArgs e)
        {
            if (dgvPaciente.CurrentRow == null) return;

            var pacienteSeleccionado = dgvPaciente.CurrentRow.DataBoundItem as Paciente;
            if (pacienteSeleccionado == null) return;

            if (pacienteSeleccionado.Ficha == null)
                pacienteSeleccionado.Ficha = new FichaMedica();

            // Abrir solo lectura para administrativo
            FichaMedicaForm ficha = new FichaMedicaForm(pacienteSeleccionado, medicoActual, soloLectura: true);
            ficha.ShowDialog();
        }

        private void btnAprobarSolicitud_Click(object sender, EventArgs e)
        {
            if (dgvSolicitudes.CurrentRow == null)
            {
                MessageBox.Show("Seleccione una solicitud para aprobar.", "Atención");
                return;
            }

            var solicitud = dgvSolicitudes.CurrentRow.DataBoundItem as SolicitudRegistro;
            if (solicitud == null)
            {
                MessageBox.Show("No se pudo obtener la solicitud seleccionada.", "Error");
                return;
            }

            // Crear nuevo paciente
            var nuevoPaciente = new Paciente
            {
                dni = solicitud.Dni,
                nombre = solicitud.Nombre,
                apellido = solicitud.Apellido,
                edad = solicitud.Edad,
                telefono = solicitud.Telefono,
                email = solicitud.Email
            };

            // Agregar al sistema
            DataRepository.Pacientes.Add(nuevoPaciente);
            DataRepository.Solicitudes.Remove(solicitud);

            DataRepository.GuardarPacientes();
            DataRepository.GuardarSolicitudes();

            CargarPlanilla();
            CargarSolicitudes();

            MessageBox.Show("Paciente registrado correctamente a partir de la solicitud.", "Éxito");



        }

        private void btnCargarDesdeSolicitud_Click(object sender, EventArgs e)
        {
            if (dgvSolicitudes.CurrentRow == null)
            {
                MessageBox.Show("Seleccione una solicitud para cargar sus datos.", "Atención");
                return;
            }

            var solicitud = dgvSolicitudes.CurrentRow.DataBoundItem as SolicitudRegistro;
            if (solicitud == null)
            {
                MessageBox.Show("No se pudo obtener la solicitud seleccionada.", "Error");
                return;
            }

            // Cargar los datos en los campos del paciente
            nDNI.Value = (decimal)solicitud.Dni;
            txtNombre.Text = solicitud.Nombre;
            txtApellido.Text = solicitud.Apellido;
            nEdad.Value = (decimal)solicitud.Edad;
            nTelefono.Value = (decimal)solicitud.Telefono;
            txtCorreo.Text = solicitud.Email;

            MessageBox.Show("Datos cargados correctamente. Ahora podés registrarlo como paciente.", "Información");


        }
    }
}
