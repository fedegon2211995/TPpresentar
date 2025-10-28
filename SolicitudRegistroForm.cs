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
    public partial class SolicitudRegistroForm : Form
    {
        public SolicitudRegistroForm()
        {
            InitializeComponent();
        }

        private void SolicitudRegistroForm_Load(object sender, EventArgs e)
        {
            // Validación básica
            if (string.IsNullOrWhiteSpace(txtNombre.Text) ||
                string.IsNullOrWhiteSpace(txtApellido.Text) ||
                string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                MessageBox.Show("Nombre, apellido y email son obligatorios.", "Advertencia");
                return;
            }

            // Crear solicitud
            var solicitud = new SolicitudRegistro
            {
                Dni = Convert.ToDouble(NumDni.Value),
                Edad = Convert.ToDouble(NumEdad.Value),
                Telefono = Convert.ToDouble(NumTelefono.Value),
                Nombre = txtNombre.Text.Trim(),
                Apellido = txtApellido.Text.Trim(),
                Email = txtEmail.Text.Trim(),
                Motivo = txtMotivo.Text.Trim()
            };


            // Guardar en repositorio
            DataRepository.Solicitudes.Add(solicitud);
            DataRepository.GuardarSolicitudes();

            MessageBox.Show("Solicitud enviada correctamente. Un administrativo la revisará.", "Éxito");
            this.Close();
        }

        private void btnEnviarSolicitud_Click(object sender, EventArgs e)
        {
            // Validación básica
            if (string.IsNullOrWhiteSpace(txtNombre.Text) ||
                string.IsNullOrWhiteSpace(txtApellido.Text) ||
                string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                MessageBox.Show("Por favor, completá los campos obligatorios: Nombre, Apellido y Email.", "Advertencia");
                return;
            }

            // Crear la solicitud con los datos ingresados
            var solicitud = new SolicitudRegistro
            {
                Dni = Convert.ToDouble(NumDni.Value),
                Edad = Convert.ToDouble(NumEdad.Value),
                Telefono = Convert.ToDouble(NumTelefono.Value),
                Nombre = txtNombre.Text.Trim(),
                Apellido = txtApellido.Text.Trim(),
                Email = txtEmail.Text.Trim(),
                Motivo = txtMotivo.Text.Trim()
            };

            // Agregar a la lista y guardar
            TPpresentar.Clases.DataRepository.Solicitudes.Add(solicitud);
            TPpresentar.Clases.DataRepository.GuardarSolicitudes();

            MessageBox.Show("Solicitud enviada correctamente. Un administrativo la revisará pronto.", "Éxito");
            this.Close();




        }
    }


}
    

