using System;

namespace prySilvaAlquilerVehiculos.Models
{
    public class Alquiler
    {
        public string Contrato { get; set; }
        public DateTime Fecha { get; set; }
        public int Tiempo { get; set; } // in days or weeks depending on context
        public Chofer Chofer { get; set; }
        public Vehiculo Vehiculo { get; set; }

        public override string ToString()
        {
            return $"{Contrato} - {Fecha.ToShortDateString()} - {Chofer?.DNI} - {Vehiculo?.Patente}";
        }
    }
}