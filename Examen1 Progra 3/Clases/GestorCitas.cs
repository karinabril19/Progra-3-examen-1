using System;
using System.Collections.Generic;

namespace BarberiaLosHermanos
{
    // Gestiona las citas (lista en memoria)
    public class GestorCitas
    {
        private readonly List<Cita> citas = new List<Cita>();

        // Crear cita: interactúa con el usuario, usa gestorClientes y gestorServicios
        public void CrearCita(GestorClientes gestorClientes, GestorServicios gestorServicios)
        {
            Console.Write("Nombre del cliente: ");
            string nombreCliente = Console.ReadLine()?.Trim() ?? string.Empty;

            Cliente cliente = gestorClientes.ObtenerClienteExacto(nombreCliente);
            if (cliente == null)
            {
                Console.WriteLine("Cliente no encontrado. ¿Desea registrarlo ahora? (s/n)");
                string opcion = Console.ReadLine()?.Trim().ToLowerInvariant() ?? "n";
                if (opcion == "s" || opcion == "si")
                {
                    Console.Write("Teléfono: ");
                    string telefono = Console.ReadLine()?.Trim() ?? string.Empty;
                    Console.Write("Correo: ");
                    string correo = Console.ReadLine()?.Trim() ?? string.Empty;

                    var creado = gestorClientes.CrearCliente(nombreCliente, telefono, correo);
                    if (creado == null)
                    {
                        Console.WriteLine("No se pudo crear el cliente. Verifique los datos.");
                        return;
                    }
                    cliente = creado;
                    Console.WriteLine("Cliente creado correctamente.");
                }
                else
                {
                    Console.WriteLine("Operación cancelada. Cliente requerido para crear la cita.");
                    return;
                }
            }

            // Seleccionar servicio
            gestorServicios.MostrarServicios();
            Console.Write("Ingrese Id del servicio deseado: ");
            if (!int.TryParse(Console.ReadLine(), out int idServicio))
            {
                Console.WriteLine("Id inválido.");
                return;
            }
            Servicio servicio = gestorServicios.ObtenerServicioPorId(idServicio);
            if (servicio == null)
            {
                Console.WriteLine("Servicio no encontrado.");
                return;
            }

            // Pedir fecha y hora
            Console.Write("Ingrese fecha y hora de la cita (ej: 2025-10-23 14:30): ");
            string fechaStr = Console.ReadLine()?.Trim() ?? string.Empty;
            if (!DateTime.TryParse(fechaStr, out DateTime fechaHora))
            {
                Console.WriteLine("Fecha/hora inválida. Use formato válido.");
                return;
            }

            // Crear cita temporal para validar
            var nuevaCita = new Cita(cliente, servicio, fechaHora);
            if (!nuevaCita.EsValida())
            {
                Console.WriteLine("La fecha de la cita no es válida. No puede ser en el pasado ni a más de 7 días.");
                return;
            }

            citas.Add(nuevaCita);
            Console.WriteLine("Cita creada correctamente.");
            nuevaCita.MostrarInfo();
        }

        // Mostrar todas las citas
        public void ConsultarCitas()
        {
            if (citas.Count == 0)
            {
                Console.WriteLine("No hay citas agendadas.");
                return;
            }

            Console.WriteLine("Citas agendadas:");
            foreach (var c in citas)
            {
                c.MostrarInfo();
            }
        }

        // Filtrar citas por día
        public void FiltrarPorDia(DateTime dia)
        {
            DateTime d = dia.Date;
            bool any = false;
            foreach (var c in citas)
            {
                if (c.FechaHora.Date == d)
                {
                    c.MostrarInfo();
                    any = true;
                }
            }
            if (!any) Console.WriteLine("No hay citas para ese día.");
        }

        // Cancelar cita por Id
        public void CancelarCitaPorId(int id)
        {
            Cita aEliminar = null;
            foreach (var c in citas)
            {
                if (c.IdCita == id)
                {
                    aEliminar = c;
                    break;
                }
            }
            if (aEliminar == null)
            {
                Console.WriteLine("Cita no encontrada.");
                return;
            }
            citas.Remove(aEliminar);
            Console.WriteLine($"Cita {id} cancelada correctamente.");
        }

        // Cancelar cita(s) por nombre del cliente (elimina todas las coincidencias)
        public void CancelarCitaPorNombre(string nombre)
        {
            if (string.IsNullOrWhiteSpace(nombre))
            {
                Console.WriteLine("Nombre inválido.");
                return;
            }

            List<Cita> aEliminar = new List<Cita>();
            foreach (var c in citas)
            {
                if (c.Cliente.Nombre.Trim().ToLowerInvariant() == nombre.Trim().ToLowerInvariant())
                {
                    aEliminar.Add(c);
                }
            }

            if (aEliminar.Count == 0)
            {
                Console.WriteLine("No se encontraron citas para ese cliente.");
                return;
            }

            foreach (var ci in aEliminar)
            {
                citas.Remove(ci);
            }
            Console.WriteLine($"Se cancelaron {aEliminar.Count} cita(s) del cliente {nombre}.");
        }
    }
}