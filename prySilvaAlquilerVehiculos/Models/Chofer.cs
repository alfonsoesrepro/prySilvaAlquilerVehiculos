using System;

namespace prySilvaAlquilerVehiculos.Models
{
    public class Chofer
    {
        public string DNI { get; set; }
        public string Licencia { get; set; }

        public override string ToString()
        {
            return $"{DNI} - Lic: {Licencia}";
        }
    }
}