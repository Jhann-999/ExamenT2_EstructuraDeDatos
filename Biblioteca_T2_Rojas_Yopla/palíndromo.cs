using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Biblioteca_T2_Rojas_Yopla
{
    public class palíndromo
    {

        public NodoLetra tope = null;
        public void Apilar(char l)
        {
            NodoLetra nuevo = new NodoLetra();
            nuevo.letra = l;
            nuevo.siguiente = tope;
            tope = nuevo;
        }
        public char Desapilar()
        {
            char val = tope.letra;
            tope = tope.siguiente;
            return val;
        }
        public bool EstaVacia() 
        { 
            return tope == null; 
        }
    }

    public class ColaLetras
    {
        public NodoLetra frente = null;
        public NodoLetra final = null;

        public void Encolar(char l)
        {
            NodoLetra nuevo = new NodoLetra();
            nuevo.letra = l;
            nuevo.siguiente = null;

            if (frente == null) { frente = nuevo; final = nuevo; }
            else { final.siguiente = nuevo; final = nuevo; }
        }
        public char Desencolar()
        {
            char val = frente.letra;
            frente = frente.siguiente;
            if (frente == null) final = null;
            return val;
        }
    }
}