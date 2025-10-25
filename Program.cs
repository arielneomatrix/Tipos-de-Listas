using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tipos_de_Listas
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Crear una lista de enteros
            List<int> numeros = new List<int>() { 1, 25, 26, 27, 66, 9, 44, 4, 9, 62, 3, 2, 47, 6, 35, 7, 24 };
            // Agregar elementos a la lista
            numeros.Add(97);
            numeros.AddRange(new int[5] { 141, 2554, 25, 214, 5 });
            Console.WriteLine("Elementos de la lista:");
            foreach (var numero in numeros)
            {
                Console.WriteLine(numero);
            }

            Console.WriteLine(" ");
            Console.ReadLine();


            // Mostrar la cantidad de elementos en la lista

            Console.WriteLine("Cantidad de elementos en la lista: " + numeros.Count);
            Console.WriteLine(" ");
            Console.ReadLine();
            // Ordenar la lista
            numeros.Sort();
            // Mostrar los elementos de la
            Console.WriteLine("Elementos de la lista ordenados:");
            foreach (int numero in numeros)
            {
                Console.WriteLine(numero);
            }
            Console.WriteLine(" ");
            Console.ReadLine();

            //Index of en la lista
            Console.WriteLine("Índices de los elementos en la lista:");
            Console.WriteLine("Número - Índice");
            Console.WriteLine("Index Of:" + numeros.IndexOf(2));
            Console.WriteLine("Index Of:" + numeros.IndexOf(2, 5));
            Console.WriteLine("Last Index Of:" + numeros.LastIndexOf(2));

            for (int i = 0; i < numeros.Count; i++)
            {
                Console.WriteLine(numeros[i]);
            }
            Console.WriteLine(" ");
            Console.ReadLine();




            // Buscar un elemento en la lista
            int buscar = 62;
            int indice = numeros.IndexOf(buscar);
            if (indice != -1)
            {
                Console.WriteLine("El número " + buscar + " se encuentra en el índice: " + indice);
            }
            else
            {
                Console.WriteLine("El número " + buscar + " no se encuentra en la lista.");
            }
            Console.WriteLine(" ");
            Console.ReadLine();

            // Eliminar un elemento de la lista
            Console.WriteLine("Elementos de la lista después de eliminar el número 25:");

            for (int i = 0; i < numeros.Count; i++)
            { 
                if (numeros[i] == 25)
                   
                  { 
                    numeros.Remove(i);

                  }
            }
            for (int i = 0; i < numeros.Count; i++)
            {
                Console.WriteLine(numeros[i]);
            }

            Console.WriteLine(" ");
            Console.ReadLine();

            bool sicontiene = numeros.Contains(100);
            Console.WriteLine("La lista contiene el número 100: " + sicontiene);

            for (int i = 0; i < numeros.Count; i++)
            {
                Console.WriteLine(numeros[i]);
            }
            Console.WriteLine(" ");
            Console.ReadLine();
            numeros.Clear();
            Console.WriteLine("Cantidad de elementos en la lista después de limpiar: " + numeros.Count);
        }

    }
}
