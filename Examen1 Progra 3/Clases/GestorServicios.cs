using System;
using System.Collections.Generic;

namespace BarberiaLosHermanos
{
    // Gestiona los servicios ofrecidos por la barbería
    public class GestorServicios
    {
        private readonly List<Servicio> servicios = new List<Servicio>();

        public GestorServicios()
        {
            // Inicializar con servicios por defecto
            servicios.Add(new Servicio("Corte Caballero", 5000m));
            servicios.Add(new Servicio("Afeitado Clásico", 4000m));
            servicios.Add(new Servicio("Corte + Barba", 8000m));
            servicios.Add(new Servicio("Facial Express", 6000m));
        }

        // Muestra todos los servicios
        public void MostrarServicios()
        {
            Console.WriteLine("Servicios disponibles:");
            foreach (var s in servicios)
            {
                s.MostrarInfo();
            }
        }

        // Agrega un servicio solicitando datos por consola
        public void AgregarServicio()
        {
            Console.Write("Nombre del servicio: ");
            string nombre = Console.ReadLine()?.Trim() ?? string.Empty;

            Console.Write("Precio: ");
            string inputPrecio = Console.ReadLine();
            decimal precio;
            try
            {
                if (!decimal.TryParse(inputPrecio, out precio))
                {
                    Console.WriteLine("Precio inválido.");
                    return;
                }
            }
            catch
            {
                Console.WriteLine("Error leyendo el precio.");
                return;
            }

            if (string.IsNullOrWhiteSpace(nombre))
            {
                Console.WriteLine("El nombre del servicio no puede quedar vacío.");
                return;
            }
            if (precio < 0)
            {
                Console.WriteLine("El precio no puede ser negativo.");
                return;
            }

            // Validar duplicado por nombre (case-insensitive)
            foreach (var s in servicios)
            {
                if (s.NombreServicio.Trim().ToLowerInvariant() == nombre.ToLowerInvariant())
                {
                    Console.WriteLine("Ya existe un servicio con ese nombre.");
                    return;
                }
            }

            servicios.Add(new Servicio(nombre, precio));
            Console.WriteLine("Servicio agregado correctamente.");
        }

        // Modificar un servicio por Id
        public void ModificarServicio()
        {
            MostrarServicios();
            Console.Write("Ingrese Id del servicio a modificar: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Id inválido.");
                return;
            }

            Servicio encontrado = null;
            foreach (var s in servicios)
            {
                if (s.IdServicio == id)
                {
                    encontrado = s;
                    break;
                }
            }

            if (encontrado == null)
            {
                Console.WriteLine("Servicio no encontrado.");
                return;
            }

            Console.Write($"Nuevo nombre (actual: {encontrado.NombreServicio}): ");
            string nuevoNombre = Console.ReadLine()?.Trim() ?? string.Empty;

            Console.Write($"Nuevo precio (actual: {encontrado.Precio}): ");
            string precioStr = Console.ReadLine();
            if (!decimal.TryParse(precioStr, out decimal nuevoPrecio))
            {
                Console.WriteLine("Precio inválido.");
                return;
            }

            if (string.IsNullOrWhiteSpace(nuevoNombre))
            {
                Console.WriteLine("El nombre no puede quedar vacío.");
                return;
            }
            if (nuevoPrecio < 0)
            {
                Console.WriteLine("El precio no puede ser negativo.");
                return;
            }

            // Verificar duplicado (excepto el mismo servicio)
            foreach (var s in servicios)
            {
                if (s.IdServicio != id && s.NombreServicio.Trim().ToLowerInvariant() == nuevoNombre.ToLowerInvariant())
                {
                    Console.WriteLine("Otro servicio ya tiene ese nombre.");
                    return;
                }
            }

            encontrado.NombreServicio = nuevoNombre;
            encontrado.Precio = nuevoPrecio;
            Console.WriteLine("Servicio modificado correctamente.");
        }

        // Eliminar servicio por Id
        public void EliminarServicio()
        {
            MostrarServicios();
            Console.Write("Ingrese Id del servicio a eliminar: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Id inválido.");
                return;
            }

            Servicio aEliminar = null;
            foreach (var s in servicios)
            {
                if (s.IdServicio == id)
                {
                    aEliminar = s;
                    break;
                }
            }

            if (aEliminar == null)
            {
                Console.WriteLine("Servicio no encontrado.");
                return;
            }

            servicios.Remove(aEliminar);
            Console.WriteLine("Servicio eliminado correctamente.");
        }

        // Permite obtener un servicio por Id (retorna null si no existe)
        public Servicio ObtenerServicioPorId(int id)
        {
            foreach (var s in servicios)
            {
                if (s.IdServicio == id) return s;
            }
            return null;
        }

        // Retorna la lista de servicios (copia)
        public List<Servicio> ListarServicios()
        {
            return new List<Servicio>(servicios);
        }
    }
}