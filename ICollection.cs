using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Progra2_Ejercicios1_
{
    public interface ICollection
    {
        bool EstaVacia();
        Object Extraer();
        Object Primero();
        bool Anadir (object o);
    }
}
