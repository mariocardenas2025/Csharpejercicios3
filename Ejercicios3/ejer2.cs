
using System;

namespace Ejercicios3
{
    public static class Contvocales
    {
        public static void Run()
        {
            string[] nombres = new string[5];
            Console.WriteLine("Ingrese los nombres de 5 amigos:");

            for (int i = 0; i < nombres.Length; i++)
            {
                Console.Write($"Nombre {i + 1}: ");
                string? input = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(input))
                {
                    Console.WriteLine("El nombre no puede estar vacío. Intente de nuevo.");
                    i--;
                    continue;
                }
                if (string.IsNullOrWhiteSpace(input))
                {
                    Console.WriteLine("El nombre no puede estar vacío. Intente de nuevo.");
                    i--;
                    continue;
                }
                nombres[i] = input;
            }

            int totalVocales = 0;
            foreach (string nombre in nombres)
            {
                foreach (char c in nombre.ToLower())
                {
                    if ("aeiou".Contains(c))
                    {
                        totalVocales++;
                    }
                }
            }

            Console.WriteLine($"El total de vocales en los nombres ingresados es: {totalVocales}");
        }
    }
}
