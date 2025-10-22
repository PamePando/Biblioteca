using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace SistemaMatriculaApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
       
            {
                
                Console.WriteLine("SISTEMA DE MATRÍCULA - UNIVERSIDAD");
                Console.WriteLine("Límite máximo: 22 créditos por ciclo");

               
                SistemaMatricula sistema = new SistemaMatricula();

                bool continuar = true;

                while (continuar)
                {
                    MostrarMenu();
                    string opcion = Console.ReadLine();

                    switch (opcion)
                    {
                        case "1":
                            InscribirMateria(sistema);
                            break;
                        case "2":
                            sistema.MostrarMateriasInscritas();
                            break;
                        case "3":
                            MostrarEstadisticas(sistema);
                            break;
                        case "0":
                            continuar = false;
                            Console.WriteLine("\n¡Gracias por usar el sistema de matrícula!");
                            break;
                        default:
                            Console.WriteLine("\nOpción inválida. Intenta de nuevo.");
                            break;
                    }

                    if (continuar)
                    {
                        Console.WriteLine("\nPresiona ENTER para continuar...");
                        Console.ReadLine();
                        Console.Clear();
                    }
                }
            }

            // Función para mostrar el menú principal
            static void MostrarMenu()
            {
               
                Console.WriteLine("MENÚ PRINCIPAL");
                Console.WriteLine("1. Inscribir materia");
                Console.WriteLine("2. Ver materias inscritas");
                Console.WriteLine("3. Ver estadísticas");
                Console.WriteLine("0. Salir");                
                Console.Write("\nSelecciona una opción: ");
            }

            // Función para inscribir una materia (usa métodos de la biblioteca)
            static void InscribirMateria(SistemaMatricula sistema)
            {
                sistema.MostrarMateriasDisponibles();
                Console.Write("\nSelecciona el número de la materia (0 para cancelar): ");

                if (int.TryParse(Console.ReadLine(), out int opcion))
                {
                    if (opcion == 0)
                    {
                        Console.WriteLine("Operación cancelada.");
                        return;
                    }
                    sistema.InscribirMateria(opcion);
                }
                else
                {
                    Console.WriteLine("Entrada inválida. Debes ingresar un número.");
                }
            }

            // Función para mostrar estadísticas
            static void MostrarEstadisticas(SistemaMatricula sistema)
            {
                Console.WriteLine("\n ESTADÍSTICAS DE MATRÍCULA");
                int creditosRestantes = sistema.ObtenerCreditosRestantes();
                Console.WriteLine($"Créditos restantes disponibles: {creditosRestantes}");

                if (creditosRestantes == 0)
                {
                    Console.WriteLine("¡Has alcanzado el límite máximo de créditos!");
                }
                else if (creditosRestantes <= 5)
                {
                    Console.WriteLine("Advertencia: Te quedan pocos créditos disponibles.");
                }
            }
        }
    }
}
    

