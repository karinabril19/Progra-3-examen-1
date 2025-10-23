using System;

namespace BarberiaLosHermanos
{
    // Representa un servicio ofrecido por la barbería
    public class Servicio
    {
        private static int _ultimoId = 0;

        public int IdServicio { get; private set; }
        public string NombreServicio { get; set; }
        public decimal Precio { get; set; }

        // Constructor que asigna Id autoincremental
        public Servicio(string nombreServicio, decimal precio)
        {
            IdServicio = ++_ultimoId;
            NombreServicio = nombreServicio ?? string.Empty;
            Precio = precio;
        }

        // Muestra información del servicio
        public void MostrarInfo()
        {
            Console.WriteLine($"[{IdServicio}] {NombreServicio} - ${Precio}");
        }
    }
}