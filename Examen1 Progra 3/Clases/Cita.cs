using System;

namespace BarberiaLosHermanos
{
    // Representa una cita agendada
    public class Cita
    {
        private static int _ultimoId = 0;

        public int IdCita { get; private set; }
        public Cliente Cliente { get; private set; }
        public Servicio Servicio { get; private set; }
        public DateTime FechaHora { get; private set; }

        // Constructor con parámetros
        public Cita(Cliente cliente, Servicio servicio, DateTime fechaHora)
        {
            IdCita = ++_ultimoId;
            Cliente = cliente;
            Servicio = servicio;
            FechaHora = fechaHora;
        }

        // Muestra la información completa de la cita
        public void MostrarInfo()
        {
            Console.WriteLine("====== Cita ======");
            Console.WriteLine($"Id: {IdCita}");
            Console.WriteLine($"Cliente: {Cliente.Nombre}");
            Console.WriteLine($"Teléfono: {Cliente.Telefono}");
            Console.WriteLine($"Servicio: {Servicio.NombreServicio} - ${Servicio.Precio}");
            Console.WriteLine($"Fecha y Hora: {FechaHora}");
            Console.WriteLine("==================");
        }

        // Valida que la cita no sea en el pasado ni a más de 7 días en el futuro
        public bool EsValida()
        {
            DateTime ahora = DateTime.Now;
            if (FechaHora < ahora)
            {
                return false;
            }
            if (FechaHora > ahora.AddDays(7))
            {
                return false;
            }
            return true;
        }
    }
}