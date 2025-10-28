using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TPpresentar.Clases
{
    public static class Utilidades
    {
        public static bool Verificar_Edad(double edad)
        {
            if (edad <= 0 || edad > 67)
            {
                MessageBox.Show("Error: la edad debe estar entre 1 y 67 años.",
                                "Edad inválida",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }


        public static bool Verificar_DNI(double dni)
        {
            // Validación: debe tener entre 7 y 8 dígitos (como en Argentina)
            if (dni < 1000000 || dni > 99999999)
            {
                MessageBox.Show("Error: el DNI debe tener entre 7 y 8 dígitos.",
                                "DNI inválido",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        public static bool Verificar_Telefono(double telefono)
        {
            // Convertimos a string para contar los dígitos
            string telefonoStr = telefono.ToString();

            
            if (telefonoStr.Length < 7 || telefonoStr.Length > 10)
            {
                MessageBox.Show("Error: el número de teléfono debe tener entre 7 y 10 dígitos.",
                                "Teléfono inválido",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return false;
            }

            
            if (telefonoStr.StartsWith("0"))
            {
                MessageBox.Show("Error: el número de teléfono no debe comenzar con 0.",
                                "Teléfono inválido",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

    }
}