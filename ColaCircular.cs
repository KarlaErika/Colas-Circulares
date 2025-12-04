using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Colas_Circulares
{
    public class ColaCircular
    {
        private string[] buffer;
        private int capacidad;
        private int head;
        private int tail;
        private int count;

        public Politica politicaActual = Politica.REJECT_NEW;

        public ColaCircular(int capacidad)
        {
            this.capacidad = capacidad;
            buffer = new string[capacidad];
            head = 0;
            tail = 0;
            count = 0;
        }

        public bool IsEmpty() => count == 0;
        public bool IsFull() => count == capacidad;
        public int Count() => count;

        public void Encolar(string cliente)
        {
            if (IsFull())
            {
                if (politicaActual == Politica.REJECT_NEW)
                {
                    Console.WriteLine($"Rechazado: {cliente} (capacidad llena)");
                    return;
                }
                else
                {
                    string eliminado = buffer[head];
                    head = (head + 1) % capacidad;
                    count--;

                    Console.WriteLine($"Se descartó al más antiguo: {eliminado}; Entró: {cliente}");
                }
            }

            buffer[tail] = cliente;
            tail = (tail + 1) % capacidad;
            count++;

            MostrarEstado();
        }

        public void Desencolar()
        {
            if (IsEmpty())
            {
                Console.WriteLine("Cola vacía. No se puede desencolar.");
                return;
            }

            string cliente = buffer[head];
            buffer[head] = null;
            head = (head + 1) % capacidad;
            count--;

            Console.WriteLine($"Desencolado: {cliente}");
            MostrarEstado();
        }

        public void MostrarEstado()
        {
            Console.WriteLine($"\nCapacidad = {capacidad} | COUNT={count} | HEAD={head} | TAIL={tail}");

            Console.Write("Buffer idx: ");
            for (int i = 0; i < capacidad; i++)
                Console.Write($"[{i}] ");

            Console.Write("\nContenido: ");
            for (int i = 0; i < capacidad; i++)
            {
                string val = buffer[i] ?? "---";
                Console.Write($"[{val}] ");
            }

            Console.Write("\nFIFO actual: ");
            if (IsEmpty())
                Console.WriteLine("(vacío)");
            else
            {
                int idx = head;
                for (int i = 0; i < count; i++)
                {
                    Console.Write(buffer[idx]);
                    if (i < count - 1)
                        Console.Write(" -> ");
                    idx = (idx + 1) % capacidad;
                }
                Console.Write("\n");
            }

            Console.WriteLine("-------------------------------------------");
        }
    }
}
