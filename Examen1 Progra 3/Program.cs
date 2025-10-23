using System;
using BarberiaLosHermanos;

class Program
{
    // Punto de entrada del programa
    static void Main(string[] args)
    {
        // Crear gestores y menú principal
        var gestorClientes = new GestorClientes();
        var gestorServicios = new GestorServicios();
        var gestorCitas = new GestorCitas();
        var menu = new MenuPrincipal(gestorClientes, gestorServicios, gestorCitas);

        // Ejecutar el menú principal (el programa permanece hasta elegir salir)
        menu.MostrarMenuPrincipal();
    }
}
