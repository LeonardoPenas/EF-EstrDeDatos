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
                Console.WriteLine("Seleccione el tipo de Restaurante");
                Console.WriteLine("1. Restaurantes Salados");
                Console.WriteLine("2. Restaurantes Dulces");
                Console.WriteLine("3. Restaurantes Disponibles");
                Console.WriteLine("0. Salir");
                Console.WriteLine("------------------------------------");
                Console.Write("Seleccione una opción: ");
                int op = int.Parse(Console.ReadLine());
                Grafo g = new Grafo(7,op);
                switch (op)
                {
                    case 1:
                        Console.WriteLine("Ingrese la cantidad de restaurantes que desea:  ");
                        int cant = int.Parse(Console.ReadLine());
                        Grafo grafo = new Grafo(cant, 1);
                        grafo.GenerarMatriz();
                        grafo.CrearGrafo();
                        grafo.MostrarMatriz();
                        float total = 0;
                        grafo.Recorrer(grafo.GetInicio(), ref total);
                        Console.Clear();
                        Console.WriteLine("--------------------------------");
                        Console.WriteLine("Gracias por usar FOOD UPN");
                        Console.WriteLine("--------------------------------");
                        Console.WriteLine("Distancia recorrida: " + total + " metros");
                        break;
                    case 2:
                        Console.WriteLine("Ingrese la cantidad de restaurantes que desea:  ");
                        int cant2 = int.Parse(Console.ReadLine());
                        Grafo grafo2 = new Grafo(cant2, 2);
                        grafo2.GenerarMatriz();
                        grafo2.CrearGrafo();
                        grafo2.MostrarMatriz();
                        float total2 = 0;
                        grafo2.Recorrer(grafo2.GetInicio(), ref total2);
                        Console.Clear();
                        Console.WriteLine("--------------------------------");
                        Console.WriteLine("Gracias por usar FOOD UPN");
                        Console.WriteLine("--------------------------------");
                        Console.WriteLine("Distancia recorrida: " + total2 + " metros");
                        break;
                    case 3:

                        Console.Clear();

                        Console.WriteLine("--------------------------------");
                        Console.WriteLine("RESTAURANTES DISPONIBLES");
                        Console.WriteLine("--------------------------------");
                        Console.WriteLine(" SALADOS");
                        Console.WriteLine("Chifa Top One");
                        Console.WriteLine("Benji's Broster");
                        Console.WriteLine("Sekai");
                        Console.WriteLine("Mama Doricha");
                        Console.WriteLine("La Casita Norteña");
                        Console.WriteLine(" Al Fondo Hay Frito");
                        Console.WriteLine();
                        Console.WriteLine(" DULCES");
                        Console.WriteLine(" Starbucks");
                        Console.WriteLine(" Dunkin");
                        Console.WriteLine(" Bubble Tea");
                        Console.WriteLine(" Yogurtland");
                        Console.WriteLine(" Pastelería Dulce");
                        Console.WriteLine(" Cremoladas");
                        Console.WriteLine("\nPresione una tecla para volver al menú...");
                        Console.ReadKey();
                        break;
                    case 0:
                        Console.WriteLine("Hasta luego.");
                        break;
                    default:
                        Console.WriteLine("Opción incorrecta.");
                        break;

                }
                
            }
        }
    }
}
