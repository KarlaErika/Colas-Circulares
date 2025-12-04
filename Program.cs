using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Colas_Circulares
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] nombres = {
            "Karla", "Ana", "Luis", "María", "Pedro",
            "Sofía", "Juan", "Pablo", "Elena", "Jorge"
        };

            ColaCircular cola = new ColaCircular(7);

            int idxNombre = 0;

            while (true)
            {
                Console.WriteLine("\n=== MENÚ ===");
                Console.WriteLine("1. Ejecutar secuencia automática");
                Console.WriteLine("2. Cambiar política (actual: " + cola.politicaActual + ")");
                Console.WriteLine("3. Salir");
                Console.Write("Elige una opción: ");
                string op = Console.ReadLine();

                if (op == "1")
                {
                    string[] secuencia = { "Encolar", "Encolar", "Encolar", "Desencolar", "Encolar", "Encolar", "Encolar", "Desencolar", "Encolar", "Desencolar", "Encolar", "Encolar" };

                    foreach (var s in secuencia)
                    {
                        if (s == "Encolar")
                        {
                            cola.Encolar(nombres[idxNombre]);
                            idxNombre = (idxNombre + 1) % nombres.Length;
                        }
                        else
                        {
                            cola.Desencolar();
                        }
                    }
                }
                else if (op == "2")
                {
                    cola.politicaActual =
                        cola.politicaActual == Politica.REJECT_NEW
                        ? Politica.DROP_OLDEST
                        : Politica.REJECT_NEW;

                    Console.WriteLine("Política cambiada a: " + cola.politicaActual);
                }
                else if (op == "3")
                {
                    break;
                }
                else
                {
                    Console.WriteLine("Opción inválida.");
                }
            }
        }
    }
}
