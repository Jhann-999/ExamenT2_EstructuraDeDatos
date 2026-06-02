using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Biblioteca_T2_Rojas_Yopla;

namespace Examen_T2_Cachi_Verastegui
{
    internal class Program
    {
        static void Main(string[] args)
        {
            PilaContenedor almacen = new PilaContenedor();
            PilaContenedor temporal = new PilaContenedor();
            Clinica clinica = new Clinica();

            int opcion;

            do
            {
                Console.Clear();
                Console.WriteLine("========================================");
                Console.WriteLine("              Todas mienten              ");
                Console.WriteLine("========================================");
                Console.WriteLine("--- Almacen (Pilas) ---");
                Console.WriteLine("1. Ingresar contenedor al almacén");
                Console.WriteLine("2. Mostrar estado del almacén");
                Console.WriteLine("3. Retirar un contenedor específico");
                Console.WriteLine("========================================");
                Console.WriteLine(" ");
                Console.WriteLine("--- Palindromo (Pilas y Colas) ---");
                Console.WriteLine("4. Verificar palabra palíndromo");
                Console.WriteLine("========================================");
                Console.WriteLine(" ");
                Console.WriteLine("--- Evento (Colas) ---");
                Console.WriteLine("5. Evento");
                Console.WriteLine("========================================");
                Console.WriteLine(" ");
                Console.WriteLine("--- Clinica (Árboles Binarios) ---");
                Console.WriteLine("6. Registrar nuevo paciente");
                Console.WriteLine("7. Buscar paciente por DNI");
                Console.WriteLine("8. Mostrar todos los pacientes");
                Console.WriteLine("========================================");
                Console.WriteLine("10. Salir del programa");
                Console.Write("Elige una opción: ");

                opcion = int.Parse(Console.ReadLine());
                switch (opcion)
                {
                    case 1:
                        Console.Write("ID del contenedor a apilar: ");
                        int idIngreso = int.Parse(Console.ReadLine());
                        almacen.Apilar(idIngreso);
                        Console.WriteLine("Contenedor ingresado.");
                        Console.ReadKey();
                        break;

                    case 2:
                        Console.WriteLine("Estado del almacén (de arriba hacia abajo):");
                        almacen.Mostrar();
                        Console.ReadKey();
                        break;

                    case 3:
                        Console.Write("ID del contenedor a retirar: ");
                        int idBuscado = int.Parse(Console.ReadLine());
                        bool encontrado = false;
                        while (!almacen.EstaVacia())
                        {
                            int actual = almacen.Desapilar();
                            if (actual == idBuscado)
                            {
                                encontrado = true;
                                Console.WriteLine("contenedor " + idBuscado + " retirado con exito");
                                break;
                            }
                            else temporal.Apilar(actual);
                        }

                        if (!encontrado) Console.WriteLine("El contenedor no existe.");
                        while (!temporal.EstaVacia()) almacen.Apilar(temporal.Desapilar());
                        Console.ReadKey();
                        break;

                    //PALÍNDROMO 
                    case 4:
                        Console.Write("escribe una palabra: ");
                        string palabra = Console.ReadLine().ToLower();

                        palíndromo pilaPalabra = new palíndromo();
                        ColaLetras colaPalabra = new ColaLetras();

                        foreach (char caracter in palabra)
                        {
                            pilaPalabra.Apilar(caracter);
                            colaPalabra.Encolar(caracter);
                        }

                        bool esPalindromo = true;
                        while (!pilaPalabra.EstaVacia())
                        {
                            if (pilaPalabra.Desapilar() != colaPalabra.Desencolar())
                            {
                                esPalindromo = false;
                                break;
                            }
                        }

                        if (esPalindromo) Console.WriteLine("si es un palíndromo");
                        else Console.WriteLine("no es un palíndromo");
                        Console.ReadKey();

                        break;

                    //EVENTO 
                    case 5:
                        Evento cola1 = new Evento();
                        Evento cola2 = new Evento();
                        Evento colaUnida = new Evento();
                        cola1.Encolar("Ana", 1111);
                        cola1.Encolar("Carlos", 2222);
                        cola1.Encolar("Elena", 3333);
                        cola2.Encolar("Beto", 4444);
                        cola2.Encolar("Daniel", 5555);

                        Console.WriteLine("Fila 1 Original (Problema en puerta):");
                        cola1.Mostrar();
                        Console.WriteLine("\nFila 2 Original:");
                        cola2.Mostrar();

                        while (!cola1.EstaVacia() || !cola2.EstaVacia())
                        {
                            if (!cola1.EstaVacia())
                            {
                                NodoPersona p1 = cola1.Desencolar();
                                colaUnida.Encolar(p1.nombre, p1.dni);
                            }
                            if (!cola2.EstaVacia())
                            {
                                NodoPersona p2 = cola2.Desencolar();
                                colaUnida.Encolar(p2.nombre, p2.dni);
                            }
                        }

                        Console.WriteLine("=== FILA ÚNICA ===");
                        colaUnida.Mostrar();
                        Console.ReadKey();
                        break;

                    //CLINICA
                    case 6:
                        Console.Write("DNI del paciente: ");
                        int dni = int.Parse(Console.ReadLine());
                        Console.Write("Nombre: ");
                        string nombre = Console.ReadLine();
                        Console.Write("Síntoma/Motivo: ");
                        string sintoma = Console.ReadLine();

                        clinica.Registrar(ref clinica.raiz_principal, dni, nombre, sintoma);
                        Console.WriteLine("registro completado");
                        Console.ReadKey();

                        break;

                    case 7:
                        Console.Write("DNI a buscar: ");
                        int dniBuscar = int.Parse(Console.ReadLine());
                        clinica.Buscar(clinica.raiz_principal, dniBuscar);
                        Console.ReadKey();
                        break;
                    case 8:
                        if (clinica.raiz_principal == null) Console.WriteLine("No hay pacientes registrados");
                        else
                        {
                            Console.WriteLine("Pacientes ordenados por DNI:");
                            clinica.MostrarPacientes(clinica.raiz_principal);
                        }
                        Console.ReadKey();
                        break;
                    case 9:
                        Console.WriteLine("Cerrando el programa");
                        break;

                    default:
                        Console.WriteLine("Opción no válida");
                        break;
                }

            } while (opcion != 10);
        }
    }
}
