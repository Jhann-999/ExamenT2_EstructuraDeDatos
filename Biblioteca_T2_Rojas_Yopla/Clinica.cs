using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Biblioteca_T2_Rojas_Yopla
{
    public class Clinica
    {
        public NodoPaciente raiz_principal = null;

        public void Registrar(ref NodoPaciente raiz, int dni, string nombre, string sintoma)
        {
            if (raiz == null)
            {
                NodoPaciente nuevo = new NodoPaciente();
                nuevo.dni = dni;
                nuevo.nombre = nombre;
                nuevo.sintoma = sintoma;
                nuevo.izquierda = null;
                nuevo.derecha = null;
                raiz = nuevo;
            }
            else if (dni < raiz.dni) Registrar(ref raiz.izquierda, dni, nombre, sintoma);
            else if (dni > raiz.dni) Registrar(ref raiz.derecha, dni, nombre, sintoma);
            else Console.WriteLine("error: el paciente con DNI " + dni + " ya está registrado.");
        }

        public void Buscar(NodoPaciente raiz, int dniBuscado)
        {
            if (raiz == null)
            {
                Console.WriteLine("paciente no encontrado.");
                return;
            }
            if (raiz.dni == dniBuscado)
            {
                Console.WriteLine("paciente encontrado: " + raiz.nombre + " | motivo: " + raiz.sintoma);
                return;
            }
            if (dniBuscado < raiz.dni)
            {
                Buscar(raiz.izquierda, dniBuscado);
            }
            else
            {
                Buscar(raiz.derecha, dniBuscado);
            }
        }

        public NodoPaciente EncontrarMinimo(NodoPaciente raiz)
        {
            if (raiz.izquierda == null) return raiz;
            return EncontrarMinimo(raiz.izquierda);
        }

        public void MostrarPacientes(NodoPaciente raiz)
        {
            if (raiz != null)
            {
                MostrarPacientes(raiz.izquierda);
                Console.WriteLine("DNI: " + raiz.dni + " paciente: " + raiz.nombre + "sintoma: " + raiz.sintoma);
                MostrarPacientes(raiz.derecha);
            }
        }
    }
}
