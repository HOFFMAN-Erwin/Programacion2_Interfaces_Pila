using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Progra2_Ejercicios1_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Pila Pila = new Pila(5);
            Console.WriteLine("Esta vacía? " + Pila.EstaVacia());

            Pila.Anadir("A");
            Pila.Anadir("B");
            Pila.Anadir("C");

            Console.WriteLine("Primero: "+Pila.Primero());
            Console.WriteLine("Extraer: "+Pila.Extraer());
            Console.WriteLine("Primero ahora: "+Pila.Primero());

            Cola cola = new Cola();

            cola.añadir("Cliente 1");
            cola.añadir("Cliente 2");
            cola.añadir("Cliente 3");

            Console.WriteLine("Primero en la cola: " + cola.primero()); // Cliente 1

            Console.WriteLine("Se atiende a: " + cola.extraer()); // Cliente 1
            Console.WriteLine("Ahora el primero es: " + cola.primero()); // Cliente 2

        }
    }
}
