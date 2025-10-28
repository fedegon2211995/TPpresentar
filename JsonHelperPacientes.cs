using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TPpresentar.Clases;

namespace TPpresentar
{
    public static class JsonHelperPacientes
    {
        private static readonly string Archivo = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "pacientes.json");

        public static void GuardarLista(List<Paciente> pacientes)
        {
            try
            {
                string json = JsonConvert.SerializeObject(pacientes, Formatting.Indented);
                File.WriteAllText(Archivo, json);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar el archivo JSON de pacientes:\n" + ex.Message);
            }
        }

        public static List<Paciente> LeerLista()
        {
            try
            {
                if (!File.Exists(Archivo))
                    return new List<Paciente>();

                string json = File.ReadAllText(Archivo);
                var lista = JsonConvert.DeserializeObject<List<Paciente>>(json);

                // 🔹 Asegurar que cada paciente tenga una ficha médica (para compatibilidad con JSON antiguos)
                if (lista != null)
                {
                    foreach (var p in lista)
                    {
                        if (p.Ficha == null)
                            p.Ficha = new FichaMedica();
                    }
                }

                return lista ?? new List<Paciente>();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al leer el archivo JSON de pacientes:\n" + ex.Message);
                return new List<Paciente>();
            }
        }

        public static string ObtenerRutaArchivo()
        {
            return Archivo;
        }
    }
}
