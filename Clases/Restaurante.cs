using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clases
{
    public class Restaurante
    {
        public string Restaurant;
        public string sabor;
        public float precio;

        public override string ToString()
        {
            return $"{Restaurant} \n(Categoria: {sabor}  --  {precio} S./)";
        }
    }
}
