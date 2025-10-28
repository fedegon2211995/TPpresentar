using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TPpresentar.Clases
{
    public class FichaMedica
    {
        public List<Consulta> Consultas { get; set; } = new List<Consulta>();

        public void AgregarConsulta(Consulta c)
        {
            if (c != null)
                Consultas.Add(c);
        }

        public void EliminarConsulta(int id)
        {
            var consulta = Consultas.FirstOrDefault(x => x.Id == id);
            if (consulta != null)
                Consultas.Remove(consulta);
        }
    }
}
