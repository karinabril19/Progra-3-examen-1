using System;

namespace BarberiaLosHermanos
{
    // Clase abstracta que representa a una persona.
    public abstract class Persona
    {
        // Nombre de la persona
        public string Nombre { get; set; }

        protected Persona(string nombre)
        {
            Nombre = nombre ?? string.Empty;
        }

        // Método abstracto para mostrar información (implementado por las subclases).
        public abstract void MostrarInfo();
    }
}