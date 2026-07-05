using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clases
{
    public class Grafo
    {
        ListaSimple l_vertices = new ListaSimple();
        int[,] ma;


        string[] Lugares = { "UPN- UNIVERSIDAD", "Chifa-Top One ", "Benji's Broster", "Sekai", "Mama Doricha", "La Casita Norteña", "Al fondo hay frito" };
        string[] Sabor = { " ", "Dulce", " Salado", " Agridulce", "Dulce", "Agridulce", "Salado", "Acido" };

        public Grafo(int cant)
        {
            Random r = new Random();
            for (int i = 0; i < cant; i++)
            {
                Restaurante c = new Restaurante();
                c.Lugar = Lugares[i];
                c.sabor = Sabor[i];
                c.precio = r.Next(10, 25);
                if (i == 0)
                {
                    c.precio = 0;
                }
                else
                {
                    c.precio = r.Next(10, 25);
                }

                l_vertices.Insertar(c);
            }
            ma = new int[cant, cant];
        }

        public Vertice GetInicio()
        {
            return l_vertices.primero;
        }
        
        public void GenerarMatriz()
        {
            Random r = new Random();
            for (int i = 0; i < ma.GetLength(0); i++)
            {
                for (int j = 0; j < ma.GetLength(1); j++)
                {
                    if (i == j)
                    {
                        ma[i, j] = 0;

                    }
                    else
                    {
                        ma[i, j] = r.Next(0, 2);
                    }

                }
            }
        }
        public void MostrarMatriz()
        {
            for (int i = 0; i < ma.GetLength(0); i++)
            {
                for (int j = 0; j < ma.GetLength(1); j++)
                {
                    Console.Write(ma[i, j] + "\t");
                }
                Console.WriteLine();
            }
        }

        public void CrearGrafo()
        {
            Random r = new Random();
            Vertice temp_i = l_vertices.primero;
            for (int i = 0; i < ma.GetLength(0); i++)
            {
                Vertice temp_j = l_vertices.primero;
                for (int j = 0; j < ma.GetLength(1); j++)
                {

                    if (ma[i, j] == 1)
                    {
                        temp_i.ls.Insertar(temp_j, r.Next(100, 500));
                    }
                    temp_j = temp_j.sig;

                }
                temp_i = temp_i.sig;
            }
        }

        public void Recorrer(Vertice v, ref float total)
        {
            Console.ReadKey();
            Console.Clear();
            Console.WriteLine("--------------------------------");
            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write("Restaurante actual: \n" + v.dato + "\n");
            Console.ResetColor();
            Console.WriteLine("--------------------------------");
            Console.WriteLine("Viajes disponibles: ");
            v.ls.Mostrar();
            Console.WriteLine("--------------------------------");
            Console.Write("Ingrese el numero de la lugar al que desea ir: ");
            int op = int.Parse(Console.ReadLine());

            if (op == 0) return;

            Arista temp = v.ls.primero;
            for (int i = 1; i < op; i++)
            {
                temp = temp.sig;
            }
            total = total + temp.metros;
            Recorrer(temp.destino, ref total);

        }
    }
}
