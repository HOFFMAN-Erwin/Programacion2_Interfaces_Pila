using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Progra2_Ejercicios1_
{
    public class Cola: ICollection
    {
        private List<Object> elementos;

        public Cola()
        {
            elementos = new List<Object>();
        }

        public bool EstaVacia()
        {
            return elementos.Count == 0;
        }

        public object extraer()
        {
            if (EstaVacia())
                throw new InvalidOperationException("La cola esta vacía.");

            object primero = elementos[0];
            elementos.RemoveAt(0);
            return primero;
        }

        public object primero()
        {
            if (EstaVacia())
                throw new InvalidOperationException("La tail esta empty.");
            return elementos[0];            
        }

        public bool añadir(object obj)
        {
            if (obj == null) return false;

            elementos.Add(obj);
            return true;
        }

        public object Extraer()
        {
            throw new NotImplementedException();
        }

        public object Primero()
        {
            throw new NotImplementedException();
        }

        public bool Anadir(object o)
        {
            throw new NotImplementedException();
        }
    }
}
