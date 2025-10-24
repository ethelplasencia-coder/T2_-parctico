using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Biblioteca; 

namespace Frutaaa
{
    class Program
    {
        static void Main(string[] args)
        {
            
            List<Frutas.Fruta> frutas = new List<Frutas.Fruta>();
            
            Frutas.OperacionesFrutas operaciones = new Frutas.OperacionesFrutas();

            Console.Write("N° de frutas que desea ingresar: ");
            int n = int.Parse(Console.ReadLine());

            for (int i = 1; i <= n; i++)
            {
                Console.Write($"Nombre de la Fruta {i}: ");
                string nombre = Console.ReadLine();

                double precio = operaciones.GenerarPrecio();
                Console.WriteLine($"Precio de {nombre}: S/.{precio}");

                frutas.Add(new Frutas.Fruta(nombre, precio));
            }

            Console.WriteLine("----------------------------------------");

            Frutas.Fruta menor = operaciones.BuscarMenorPrecio(frutas);
            Console.WriteLine($"Fruta de menor precio: {menor.Nombre}");
            Console.WriteLine($"Precio: S/.{menor.Precio}");
        }
    }
}
