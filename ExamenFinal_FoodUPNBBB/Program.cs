using Clases;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamenFinal_FoodUPNBBB
{
    internal class Program
    {
        static void Main(string[] args)
        {
            {
                Console.Title = "FOOD UPN";

                Console.WriteLine("---------------------------------");
                Console.WriteLine("          FOOD UPN");
                Console.WriteLine("---------------------------------");
                Console.WriteLine("Ingrese la cantidad de opciones que desea");
                int op = int.Parse(Console.ReadLine());
                Grafo g = new Grafo(op);    
                g.GenerarMatriz();
                g.MostrarMatriz();
                g.CrearGrafo();
                float total = 0;
                g.Recorrer(g.GetInicio(), ref total);
                Console.Clear();
                Console.WriteLine("==============================");
                Console.WriteLine("Gracias por usar FOOD UPN");
                Console.WriteLine("==============================");
                Console.WriteLine("Distancia recorrida: " + total + " metros");
            }
        }
    }
}
