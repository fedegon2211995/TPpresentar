using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TPpresentar.Clases
{
    public class Medico
    {
       
        

        [DisplayName("Matricula")]
        public double matricula { get; set; }

        [DisplayName("Nombre")]
        public string nombre { get; set; }

        [DisplayName("Apellido")]
        public string apellido { get; set; }

        [DisplayName("Especialidad")]
        public string especialidad { get; set; }

        [DisplayName("Email")]
        public string email { get; set; }


        [DisplayName("Telefono")]
        public double telefono { get; set; }

       
      
        
        
        

        public string MatriculaYNombre => $"Dr/a. {nombre} {apellido} - Mat: {matricula} - {especialidad}";
    }
}
