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
    public partial class MenuA : Form
    {
        public MenuA()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            CargarP cargarP = new CargarP();
            cargarP.Show();
        }

        private void btnModM_Click(object sender, EventArgs e)
        {
            Cargar_Medico cargar_Medico = new Cargar_Medico();
            cargar_Medico.Show();
        }
    }
}
