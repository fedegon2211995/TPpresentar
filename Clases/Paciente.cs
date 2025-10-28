using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TPpresentar.Clases
{
    public class Paciente
    {
        [DisplayName("Dni")]
        public double dni { get; set; }


        [DisplayName("Nombre")]
        public string nombre { get; set; }

        [DisplayName("Apellido")]
        public string apellido { get; set; }

        [DisplayName("Edad")]
        public double edad { get; set; }

        [DisplayName("Telefono")]
        public double telefono { get; set; }

        [DisplayName("Email")]
        public string email { get; set; }



        public FichaMedica Ficha { get; set; } = new FichaMedica();



        public string NombreCompleto => $"{apellido}, {nombre} (DNI: {dni})";


    }
}
