using System;

namespace prySilvaAlquilerVehiculos.Models
{
    public class Vehiculo
    {
        public string Marca { get; set; }
        public string Modelo { get; set; }
        public int Anio { get; set; }
        public string Patente { get; set; }
        public bool Seguro { get; set; }

        public override string ToString()
        {
            return $"{Marca} {Modelo} ({Anio}) - {Patente} - Seguro: {(Seguro?"Sí":"No")}";
        }
    }
}