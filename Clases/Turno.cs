using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TPpresentar.Clases
{
    public enum TurnoEstado
    {
        Pendiente,
        Confirmado,
        Cancelado,
        Finalizado,
        InformeSolicitado
    }
    public class Turno
    {
        public int Id { get; set; }
        public Paciente Paciente { get; set; }
        public Medico Medico { get; set; }
        public string Especialidad { get; set; }
        public DateTime FechaHora { get; set; }
        public TurnoEstado Estado { get; set; } = TurnoEstado.Pendiente;
        public string Informe { get; set; } = "";
        public string SolicitudInforme { get; set; } = "";

        // Propiedades útiles para DataGridView / ComboBoxes
        public string PacienteNombre => Paciente != null ? $"{Paciente.apellido}, {Paciente.nombre} " : "";
        public string MedicoNombre => Medico != null ? $"Dr/a. {Medico.nombre} {Medico.apellido} (Mat: {Medico.matricula})" : "";

        public string PacienteDNI => Paciente != null ? $" {Paciente.dni}" : "";

       




    }
}
