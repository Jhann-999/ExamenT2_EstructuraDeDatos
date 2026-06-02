using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Biblioteca_T2_Rojas_Yopla
{
    public class PilaContenedor
    {
        public NodoContenedor tope = null;

        public void Apilar(int id)
        {
            NodoContenedor nuevo = new NodoContenedor();
            nuevo.id = id;
            nuevo.siguiente = tope;
            tope = nuevo;
        }
        public int Desapilar()
        {
            if (tope == null)
            {
                Console.WriteLine("Esta Vacia");
            }
            int valorRetirado = tope.id;
            tope = tope.siguiente;
            return valorRetirado;
        }

        public bool EstaVacia()
        {
            return tope == null;
        }

        public void Mostrar()
        {
            NodoContenedor actual = tope;
            while (actual != null)
            {
                Console.WriteLine(actual.id);
                actual = actual.siguiente;
            }
        }
    }
}
