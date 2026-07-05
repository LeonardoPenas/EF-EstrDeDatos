using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clases
{
    public class Vertice
    {
        public Restaurante dato;
        //lista simple
        public Vertice sig = null;

        //grafo
        public ListaArista ls = new ListaArista();
    }
}
