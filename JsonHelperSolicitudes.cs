using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TPpresentar.Clases;

namespace TPpresentar
{
    public static class JsonHelperSolicitudes
    {
        private static string ruta = "solicitudes.json";

        public static void GuardarLista(List<SolicitudRegistro> lista)
        {
            var json = JsonConvert.SerializeObject(lista, Formatting.Indented);
            File.WriteAllText(ruta, json);
        }

        public static List<SolicitudRegistro> LeerLista()
        {
            if (!File.Exists(ruta)) return new List<SolicitudRegistro>();
            var json = File.ReadAllText(ruta);
            return JsonConvert.DeserializeObject<List<SolicitudRegistro>>(json);
        }
    }

}
