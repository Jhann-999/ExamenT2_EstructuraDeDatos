using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Biblioteca_T2_Rojas_Yopla
{
    public class Evento
    {
        public NodoPersona frente = null;
        public NodoPersona final = null;

        public void Encolar(string nombre, int dni)
        {
            NodoPersona nuevo = new NodoPersona();
            nuevo.nombre = nombre;
            nuevo.dni = dni;
            nuevo.siguiente = null;

            if (frente == null) 
            {  
                frente = nuevo; 
                final = nuevo; 
            }
            else 
            { 
                final.siguiente = nuevo; 
                final = nuevo; 
            }
        }

        public NodoPersona Desencolar()
        {
            NodoPersona retirado = frente;
            frente = frente.siguiente;
            if (frente == null) final = null;
            return retirado;
        }

        public bool EstaVacia() 
        { 
            return frente == null; 
        }

        public void Mostrar()
        {
            NodoPersona actual = frente;
            while (actual != null)
            {
                Console.WriteLine("  " + actual.nombre + " (DNI: " + actual.dni + ")");
                actual = actual.siguiente;
            }
        }
    }
}
