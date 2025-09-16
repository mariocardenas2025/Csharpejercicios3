using System;

namespace Ejercicios3
{
    public static class CopiarArreglo
    {
        public static void Run()
        {
            int[] original = new int[6];
            int[] copia = new int[6];

            // Solicitar al usuario que ingrese 6 números
            Console.WriteLine("Ingrese 6 números:");
            for (int i = 0; i < original.Length; i++)
            {
                Console.Write($"Número {i + 1}: ");
                string? input = Console.ReadLine();
                while (input == null || !int.TryParse(input, out original[i]))
                {
                    Console.Write("Entrada inválida. Por favor ingrese un número: ");
                    input = Console.ReadLine();
                }
            }

            // Copiar los valores al segundo arreglo
            for (int i = 0; i < original.Length; i++)
            {
                copia[i] = original[i];
            }

            // Mostrar ambos arreglos
            Console.WriteLine("\nArreglo original:");
            foreach (int num in original)
            {
                Console.Write(num + " ");
            }

            Console.WriteLine("\nArreglo copia:");
            foreach (int num in copia)
            {
                Console.Write(num + " ");
            }
        }
    }
}