using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Biblioteca_T2_Rojas_Yopla
{
    public class NodoContenedor
    {
        public int id;
        public NodoContenedor siguiente;
    }

    public class NodoLetra
    {
        public char letra;
        public NodoLetra siguiente;
    }

    public class NodoPersona
    {
        public string nombre;
        public int dni;
        public NodoPersona siguiente;
    }

    public class NodoPaciente
    {
        public int dni;
        public string nombre;
        public string sintoma;
        public NodoPaciente izquierda;
        public NodoPaciente derecha;
    }   
}
