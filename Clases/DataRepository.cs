using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TPpresentar.Clases
{
    public static class DataRepository
    {
        // BindingList para facilitar enlace con controles visuales (DataGridView, ComboBox, etc.)

        public static BindingList<Paciente> Pacientes { get; private set; } = new BindingList<Paciente>();

        public static BindingList<Turno> Turnos { get; } = new BindingList<Turno>();

        public static BindingList<Medico> Medicos { get; private set; }

        public static BindingList<SolicitudRegistro> Solicitudes { get; private set; } = new BindingList<SolicitudRegistro>();



        static DataRepository()
        {
            // Cargar los médicos desde JSON al iniciar
            var lista = JsonHelper.LeerLista();
            Medicos = new BindingList<Medico>(lista);
            Pacientes = new BindingList<Paciente>(JsonHelperPacientes.LeerLista());
            CargarSolicitudes();
        }

        public static void GuardarMedicos()
        {
            JsonHelper.GuardarLista(new List<Medico>(Medicos));
        }
        public static void GuardarPacientes()
        {
            JsonHelperPacientes.GuardarLista(new List<Paciente>(Pacientes));
        }
        public static void GuardarSolicitudes()
        {
            var lista = new List<SolicitudRegistro>(Solicitudes);
            JsonHelperSolicitudes.GuardarLista(lista);
        }

        public static void CargarSolicitudes()
        {
            var lista = JsonHelperSolicitudes.LeerLista();
            Solicitudes = new BindingList<SolicitudRegistro>(lista ?? new List<SolicitudRegistro>());
        }
    }
}

