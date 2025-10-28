using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TPpresentar.Clases
{
        public class Consulta
    {
        public int Id { get; set; }                 // id interno
        public DateTime Fecha { get; set; }        // fecha de la consulta
        public string Medico { get; set; }         // nombre o matrícula del médico
        public string Diagnostico { get; set; } = "";
        public string Prescripcion { get; set; } = "";
        public string Observaciones { get; set; } = "";

        // Propiedad para mostrar en DataGridView si se requiere
        public string FechaResumen => Fecha.ToString("dd/MM/yyyy HH:mm");
    }
}
