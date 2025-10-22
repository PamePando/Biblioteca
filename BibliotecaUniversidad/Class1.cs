using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BibliotecaUniversidad
{
    public class Class1
    {
   
    public class Materia
        {
            public string Nombre { get; set; }
            public int Creditos { get; set; }

            public Materia(string nombre, int creditos)
            {
                Nombre = nombre;
                Creditos = creditos;
            }
        }

      
        public class SistemaMatricula
        {
            private const int CREDITOS_MAXIMOS = 22;
            private List<Materia> materiasDisponibles;
            private List<Materia> materiasInscritas;
            private int creditosActuales;

            public SistemaMatricula()
            {
                materiasDisponibles = new List<Materia>();
                materiasInscritas = new List<Materia>();
                creditosActuales = 0;
                InicializarMaterias();
            }

            
            private void InicializarMaterias()
            {
                materiasDisponibles.Add(new Materia("Fundamentos de algoritmos", 5));
                materiasDisponibles.Add(new Materia("Fundamentos de Programación", 5));
                materiasDisponibles.Add(new Materia("Introducción a la Ingeniería de Sistemas Computacionales", 3));
                materiasDisponibles.Add(new Materia("Estructura de Datos", 7));
                materiasDisponibles.Add(new Materia("Gestión de base de datos", 5));
            }

           
            public void MostrarMateriasDisponibles()
            {
                Console.WriteLine("\nMATERIAS DISPONIBLES");
                for (int i = 0; i < materiasDisponibles.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. {materiasDisponibles[i].Nombre} ({materiasDisponibles[i].Creditos} créditos)");
                }
            }

            
            public bool PuedeInscribir(int creditos)
            {
                return (creditosActuales + creditos) <= CREDITOS_MAXIMOS;
            }

            
            public bool InscribirMateria(int opcion)
            {
                if (opcion < 1 || opcion > materiasDisponibles.Count)
                {
                    Console.WriteLine("Opción inválida.");
                    return false;
                }

                Materia materiaSeleccionada = materiasDisponibles[opcion - 1];

               
                if (materiasInscritas.Contains(materiaSeleccionada))
                {
                    Console.WriteLine("Ya estás inscrito en esta materia.");
                    return false;
                }

                
                if (!PuedeInscribir(materiaSeleccionada.Creditos))
                {
                    Console.WriteLine($"No puedes inscribirte. Excederías el límite de {CREDITOS_MAXIMOS} créditos.");
                    Console.WriteLine($"Créditos actuales: {creditosActuales}");
                    Console.WriteLine($"Créditos de la materia: {materiaSeleccionada.Creditos}");
                    Console.WriteLine($"Total si te inscribes: {creditosActuales + materiaSeleccionada.Creditos}");
                    return false;
                }

               
                materiasInscritas.Add(materiaSeleccionada);
                creditosActuales += materiaSeleccionada.Creditos;
                Console.WriteLine($"\n✓ Materia '{materiaSeleccionada.Nombre}' inscrita correctamente.");
                Console.WriteLine($"Créditos actuales: {creditosActuales}/{CREDITOS_MAXIMOS}");
                return true;
            }

            
            public void MostrarMateriasInscritas()
            {
                Console.WriteLine("\n=== TUS MATERIAS INSCRITAS ===");
                if (materiasInscritas.Count == 0)
                {
                    Console.WriteLine("No tienes materias inscritas aún.");
                }
                else
                {
                    foreach (var materia in materiasInscritas)
                    {
                        Console.WriteLine($"- {materia.Nombre} ({materia.Creditos} créditos)");
                    }
                    Console.WriteLine($"\nTotal de créditos: {creditosActuales}/{CREDITOS_MAXIMOS}");
                }
            }

            
            public int ObtenerCreditosRestantes()
            {
                return CREDITOS_MAXIMOS - creditosActuales;
            }
        }
    }
}

