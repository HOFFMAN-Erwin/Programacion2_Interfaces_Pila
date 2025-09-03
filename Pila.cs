using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Progra2_Ejercicios1_
{
    public class Pila:ICollection
    {
        private Object[] elementos;
        private int contador;

        public Pila (int capacidad)
        {
            elementos = new object[capacidad];
            contador = 0;
        }

        public bool EstaVacia()
        {
            return contador == 0;
        }

        public object Extraer()
        {
            if (EstaVacia())
                return null;

            contador--;
            object elemento = elementos[contador];
            elementos[contador] = null;
            return elemento;
        }
        public object Primero()
        {
            if (EstaVacia())
                return null;

            return elementos[contador - 1];
        }

        public bool Anadir(object o)
        {
            if (contador == elementos.Length)
                return false; 

            elementos[contador] = o;
            contador++;
            return true;
        }
    }
}
