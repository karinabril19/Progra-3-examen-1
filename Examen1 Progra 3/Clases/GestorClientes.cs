using System;
using System.Collections.Generic;

namespace BarberiaLosHermanos
{
    // Gestiona operaciones sobre clientes con una lista privada
    public class GestorClientes
    {
        private readonly List<Cliente> clientes = new List<Cliente>();

        // Agrega un cliente solicitando datos por consola (validaciones incluidas)
        public void AgregarCliente()
        {
            Console.WriteLine("Registrar nuevo cliente:");
            Console.Write("Nombre: ");
            string nombre = Console.ReadLine()?.Trim() ?? string.Empty;

            Console.Write("Teléfono: ");
            string telefono = Console.ReadLine()?.Trim() ?? string.Empty;

            Console.Write("Correo: ");
            string correo = Console.ReadLine()?.Trim() ?? string.Empty;

            // Validaciones básicas
            if (string.IsNullOrWhiteSpace(nombre) || string.IsNullOrWhiteSpace(telefono) || string.IsNullOrWhiteSpace(correo))
            {
                Console.WriteLine("Error: Nombre, teléfono y correo son obligatorios.");
                return;
            }

            if (!correo.Contains("@"))
            {
                Console.WriteLine("Error: Formato de correo inválido.");
                return;
            }

            clientes.Add(new Cliente(nombre, telefono, correo));
            Console.WriteLine("Cliente registrado correctamente.");
        }

        // Busca clientes cuyo nombre contenga el texto (búsqueda simple, case-insensitive)
        public List<Cliente> BuscarClientePorNombre(string nombre)
        {
            List<Cliente> resultados = new List<Cliente>();
            if (string.IsNullOrWhiteSpace(nombre)) return resultados;

            string busqueda = nombre.Trim().ToLowerInvariant();
            foreach (var c in clientes)
            {
                if (c.Nombre != null && c.Nombre.ToLowerInvariant().Contains(busqueda))
                {
                    resultados.Add(c);
                }
            }
            return resultados;
        }

        // Muestra todos los clientes
        public void MostrarClientes()
        {
            if (clientes.Count == 0)
            {
                Console.WriteLine("No hay clientes registrados.");
                return;
            }

            Console.WriteLine("Lista de clientes:");
            foreach (var c in clientes)
            {
                c.MostrarInfo();
            }
        }

        // Retorna un cliente cuyo nombre coincida exactamente (case-insensitive), o null si no existe
        public Cliente ObtenerClienteExacto(string nombre)
        {
            if (string.IsNullOrWhiteSpace(nombre)) return null;
            string buscado = nombre.Trim().ToLowerInvariant();
            foreach (var c in clientes)
            {
                if (c.Nombre != null && c.Nombre.Trim().ToLowerInvariant() == buscado)
                {
                    return c;
                }
            }
            return null;
        }

        // Permite agregar un cliente programáticamente (usado desde creación de citas)
        public Cliente CrearCliente(string nombre, string telefono, string correo)
        {
            if (string.IsNullOrWhiteSpace(nombre) || string.IsNullOrWhiteSpace(telefono) || string.IsNullOrWhiteSpace(correo))
            {
                return null;
            }
            if (!correo.Contains("@")) return null;

            var nuevo = new Cliente(nombre, telefono, correo);
            clientes.Add(nuevo);
            return nuevo;
        }
    }
}