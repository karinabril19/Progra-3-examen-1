using System;

namespace BarberiaLosHermanos
{
    // Clase que presenta menús y coordina la interacción con los gestores
    public class MenuPrincipal
    {
        private readonly GestorClientes gestorClientes;
        private readonly GestorServicios gestorServicios;
        private readonly GestorCitas gestorCitas;

        public MenuPrincipal(GestorClientes gc, GestorServicios gs, GestorCitas gci)
        {
            gestorClientes = gc;
            gestorServicios = gs;
            gestorCitas = gci;
        }

        // Bucle principal del menú
        public void MostrarMenuPrincipal()
        {
            bool salir = false;
            while (!salir)
            {
                Console.WriteLine();
                Console.WriteLine("--- MENÚ PRINCIPAL ---");
                Console.WriteLine("1. Gestión de Citas");
                Console.WriteLine("2. Control de Clientes");
                Console.WriteLine("3. Servicios y Precios");
                Console.WriteLine("4. Salir");
                Console.Write("Seleccione una opción: ");

                string opcion = Console.ReadLine()?.Trim() ?? string.Empty;
                switch (opcion)
                {
                    case "1":
                        MenuCitas();
                        break;
                    case "2":
                        MenuClientes();
                        break;
                    case "3":
                        MenuServicios();
                        break;
                    case "4":
                        salir = true;
                        break;
                    default:
                        Console.WriteLine("Opción inválida.");
                        break;
                }
            }

            Console.WriteLine("Saliendo... ¡Hasta luego!");
        }

        // Submenú de clientes
        public void MenuClientes()
        {
            bool volver = false;
            while (!volver)
            {
                Console.WriteLine();
                Console.WriteLine("--- CONTROL DE CLIENTES ---");
                Console.WriteLine("1. Registrar cliente");
                Console.WriteLine("2. Buscar cliente");
                Console.WriteLine("3. Mostrar todos");
                Console.WriteLine("4. Volver");
                Console.Write("Seleccione una opción: ");

                string op = Console.ReadLine()?.Trim() ?? string.Empty;
                switch (op)
                {
                    case "1":
                        gestorClientes.AgregarCliente();
                        break;
                    case "2":
                        Console.Write("Ingrese nombre a buscar: ");
                        string busq = Console.ReadLine()?.Trim() ?? string.Empty;
                        var resultados = gestorClientes.BuscarClientePorNombre(busq);
                        if (resultados.Count == 0)
                        {
                            Console.WriteLine("No se encontraron clientes.");
                        }
                        else
                        {
                            foreach (var c in resultados) c.MostrarInfo();
                        }
                        break;
                    case "3":
                        gestorClientes.MostrarClientes();
                        break;
                    case "4":
                        volver = true;
                        break;
                    default:
                        Console.WriteLine("Opción inválida.");
                        break;
                }
            }
        }

        // Submenú de citas
        public void MenuCitas()
        {
            bool volver = false;
            while (!volver)
            {
                Console.WriteLine();
                Console.WriteLine("--- GESTIÓN DE CITAS ---");
                Console.WriteLine("1. Crear cita");
                Console.WriteLine("2. Consultar todas las citas");
                Console.WriteLine("3. Filtrar por día");
                Console.WriteLine("4. Cancelar cita por Id");
                Console.WriteLine("5. Cancelar citas por nombre de cliente");
                Console.WriteLine("6. Volver");
                Console.Write("Seleccione una opción: ");

                string op = Console.ReadLine()?.Trim() ?? string.Empty;
                switch (op)
                {
                    case "1":
                        gestorCitas.CrearCita(gestorClientes, gestorServicios);
                        break;
                    case "2":
                        gestorCitas.ConsultarCitas();
                        break;
                    case "3":
                        Console.Write("Ingrese día a filtrar (ej: 2025-10-23): ");
                        string dia = Console.ReadLine()?.Trim() ?? string.Empty;
                        if (DateTime.TryParse(dia, out DateTime fecha))
                        {
                            gestorCitas.FiltrarPorDia(fecha);
                        }
                        else
                        {
                            Console.WriteLine("Fecha inválida.");
                        }
                        break;
                    case "4":
                        Console.Write("Ingrese Id de la cita a cancelar: ");
                        if (int.TryParse(Console.ReadLine(), out int id))
                        {
                            gestorCitas.CancelarCitaPorId(id);
                        }
                        else
                        {
                            Console.WriteLine("Id inválido.");
                        }
                        break;
                    case "5":
                        Console.Write("Ingrese nombre del cliente: ");
                        string nombre = Console.ReadLine()?.Trim() ?? string.Empty;
                        gestorCitas.CancelarCitaPorNombre(nombre);
                        break;
                    case "6":
                        volver = true;
                        break;
                    default:
                        Console.WriteLine("Opción inválida.");
                        break;
                }
            }
        }

        // Submenú de servicios
        public void MenuServicios()
        {
            bool volver = false;
            while (!volver)
            {
                Console.WriteLine();
                Console.WriteLine("--- SERVICIOS Y PRECIOS ---");
                Console.WriteLine("1. Mostrar servicios");
                Console.WriteLine("2. Agregar servicio");
                Console.WriteLine("3. Modificar servicio");
                Console.WriteLine("4. Eliminar servicio");
                Console.WriteLine("5. Volver");
                Console.Write("Seleccione una opción: ");

                string op = Console.ReadLine()?.Trim() ?? string.Empty;
                switch (op)
                {
                    case "1":
                        gestorServicios.MostrarServicios();
                        break;
                    case "2":
                        gestorServicios.AgregarServicio();
                        break;
                    case "3":
                        gestorServicios.ModificarServicio();
                        break;
                    case "4":
                        gestorServicios.EliminarServicio();
                        break;
                    case "5":
                        volver = true;
                        break;
                    default:
                        Console.WriteLine("Opción inválida.");
                        break;
                }
            }
        }
    }
}