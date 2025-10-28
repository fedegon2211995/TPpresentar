using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TPpresentar
{
    public partial class Menu_Principal : Form
    {
        public Menu_Principal()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void Menu_Principal_Load(object sender, EventArgs e)
        {

        }

        private void btnA_Click(object sender, EventArgs e)
        {
            string password = Microsoft.VisualBasic.Interaction.InputBox(
                "Ingrese la contraseña para acceder al menú administrativo:",
                "Acceso restringido",
                "");

            if (password == "1234")
            {
                MenuA menu = new MenuA();
                menu.Show();
            }
            else if (password != "")
            {
                MessageBox.Show("Contraseña incorrecta.", "Acceso denegado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnP_Click(object sender, EventArgs e)
        {
            Turnos_Pacientes turnos_Pacientes = new Turnos_Pacientes();
            turnos_Pacientes.Show();
        }

        private void btnM_Click(object sender, EventArgs e)
        {

            string password = Microsoft.VisualBasic.Interaction.InputBox(
        "Ingrese la contraseña para acceder al menú de medicos:",
        "Acceso restringido",
        "");

            if (password == "medico")
            {
                FormTurnosMedico formTurnosMedico = new FormTurnosMedico();
                formTurnosMedico.ShowDialog();
            }
            else if (password != "")
            {
                MessageBox.Show("Contraseña incorrecta.", "Acceso denegado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }
    }
}
 