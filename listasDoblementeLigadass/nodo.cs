using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace listasDoblementeLigadass
{
    internal class nodo
    {
        public int valor { get; set; }
        public nodo Prev { get; set; }
        public nodo next { get; set; }

        public nodo(int valor)
        {
            valor = valor;
            Prev = null;
            next = null;
        }
    }
}
