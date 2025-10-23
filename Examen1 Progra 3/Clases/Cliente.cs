using System;

namespace BarberiaLosHermanos
{
    // Cliente hereda de Persona
    public class Cliente : Persona
    {
        public string Telefono { get; set; }
        public string Correo { get; set; }

        // Constructor con parámetros
        public Cliente(string nombre, string telefono, string correo)
            : base(nombre)
        {
            Telefono = telefono ?? string.Empty;
            Correo = correo ?? string.Empty;
        }

        // Muestra la información del cliente
        public override void MostrarInfo()
        {
            Console.WriteLine("---- Cliente ----");
            Console.WriteLine($"Nombre : {Nombre}");
            Console.WriteLine($"Teléfono: {Telefono}");
            Console.WriteLine($"Correo : {Correo}");
            Console.WriteLine("-----------------");
        }
    }
}