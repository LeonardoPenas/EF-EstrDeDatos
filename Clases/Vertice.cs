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
        public Vertice sig = null;
        public ListaArista ls = new ListaArista();
    }
}
