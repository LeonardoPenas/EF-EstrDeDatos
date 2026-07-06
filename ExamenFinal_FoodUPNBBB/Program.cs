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

                Console.WriteLine("--------------------------------------");
                Console.WriteLine("              FOOD UPN");
                Console.WriteLine("--------------------------------------");
                Console.WriteLine("¿Dónde te encuentras?");
                Console.WriteLine("1. UPN - UNIVERSIDAD");
                Console.WriteLine("2. Plaza de Armas");
                Console.WriteLine("3. Open Plaza");
                Console.WriteLine("4. Real Plaza");
                Console.WriteLine("5. Hospital Regional");
                Console.WriteLine("6. Mega Plaza");
                Console.WriteLine("7. Centro Cívico");
                Console.WriteLine("--------------------------------------");
                Console.Write("Seleccione una ubicación: ");

                int lugar = int.Parse(Console.ReadLine());

                string ubicacionActual = "";

                switch (lugar)
                {
                    case 1:
                        ubicacionActual = "UPN - UNIVERSIDAD";
                        break;

                    case 2:
                        ubicacionActual = "Plaza de Armas";
                        break;

                    case 3:
                        ubicacionActual = "Open Plaza";
                        break;

                    case 4:
                        ubicacionActual = "Real Plaza";
                        break;

                    case 5:
                        ubicacionActual = "Hospital Regional";
                        break;

                    case 6:
                        ubicacionActual = "Mega Plaza";
                        break;

                    case 7:
                        ubicacionActual = "Centro Cívico";
                        break;

                    default:
                        Console.WriteLine("Ubicación incorrecta.");
                        return;
                }

                Console.Clear();

                Console.WriteLine("--------------------------------------");
                Console.WriteLine("Ubicación actual: " + ubicacionActual);
                Console.WriteLine("--------------------------------------");
                Console.WriteLine("Seleccione el tipo de Restaurante");
                Console.WriteLine("1. Restaurantes Salados");
                Console.WriteLine("2. Restaurantes Dulces");
                Console.WriteLine("3. Restaurantes Disponibles");
                Console.WriteLine("0. Salir");
                Console.WriteLine("--------------------------------------");
                Console.Write("Seleccione una opción: ");

                int op = int.Parse(Console.ReadLine());

                switch (op)
                {
                    case 1:

                        Console.Clear();

                        Console.WriteLine("--------------------------------------");
                        Console.WriteLine("Buscando restaurantes cercanos a:");
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine(ubicacionActual);
                        Console.ResetColor();
                        Console.WriteLine("--------------------------------------");

                        Grafo grafo = new Grafo(6, 1);

                        grafo.GenerarMatriz();
                        grafo.CrearGrafo();
                        //grafo.MostrarMatriz();

                        float total = 0;

                        grafo.Recorrer(grafo.GetInicio(), ref total);

                        Console.Clear();

                        Console.WriteLine("--------------------------------------");
                        Console.WriteLine("Gracias por usar FOOD UPN");
                        Console.WriteLine("--------------------------------------");
                        Console.WriteLine("Distancia total recorrida: " + total + " metros");

                        break;

                    case 2:

                        Console.Clear();

                        Console.WriteLine("--------------------------------------");
                        Console.WriteLine("Buscando restaurantes cercanos a:");
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine(ubicacionActual);
                        Console.ResetColor();
                        Console.WriteLine("--------------------------------------");

                        Grafo grafo2 = new Grafo(6, 2);

                        grafo2.GenerarMatriz();
                        grafo2.CrearGrafo();
                        //grafo2.MostrarMatriz();

                        float total2 = 0;

                        grafo2.Recorrer(grafo2.GetInicio(), ref total2);

                        Console.Clear();

                        Console.WriteLine("--------------------------------------");
                        Console.WriteLine("Gracias por usar FOOD UPN");
                        Console.WriteLine("--------------------------------------");
                        Console.WriteLine("Distancia total recorrida: " + total2 + " metros");

                        break;

                    case 3:

                        Console.Clear();

                        Console.WriteLine("--------------------------------------");
                        Console.WriteLine("RESTAURANTES DISPONIBLES");
                        Console.WriteLine("--------------------------------------");

                        Console.WriteLine("SALADOS");
                        Console.WriteLine("- Top One");
                        Console.WriteLine("- Benji's Broster");
                        Console.WriteLine("- Sekai");
                        Console.WriteLine("- Mama Doricha");
                        Console.WriteLine("- La Casita Norteña");
                        Console.WriteLine("- Al Fondo Hay Frito");

                        Console.WriteLine();

                        Console.WriteLine("DULCES");
                        Console.WriteLine("- Starbucks");
                        Console.WriteLine("- Dunkin");
                        Console.WriteLine("- Bubble Tea");
                        Console.WriteLine("- Yogurtland");
                        Console.WriteLine("- Pastelería Dulce");
                        Console.WriteLine("- Cremoladas");

                        Console.WriteLine();
                        Console.WriteLine("Presione una tecla para continuar...");
                        Console.ReadKey();

                        break;

                    case 0:

                        Console.WriteLine("Hasta luego.");
                        break;

                    default:

                        Console.WriteLine("Opción incorrecta.");
                        break;
                }

                Console.ReadKey();
            }
        }
    }
}
                

                
            
        
        
    

