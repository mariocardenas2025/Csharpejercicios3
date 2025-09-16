
using System;

namespace Ejercicios3
{
    public static class Numerosarreglo
    {
        public static void Run()
        {
            int[] numeros = new int[12];

            Console.WriteLine("Ingrese 12 números enteros:");
            for (int i = 0; i < numeros.Length; i++)
            {
                Console.Write($"Número {i + 1}: ");
                string? input = Console.ReadLine();
                while (input == null || !int.TryParse(input, out numeros[i]))
                {
                    Console.Write("Entrada inválida. Ingrese un número entero: ");
                    input = Console.ReadLine();
                }
            }

            Console.Write("Ingrese el número a verificar: ");
            string? verificarInput = Console.ReadLine();
            int numeroVerificar;
            while (verificarInput == null || !int.TryParse(verificarInput, out numeroVerificar))
            {
                Console.Write("Entrada inválida. Ingrese un número entero: ");
                verificarInput = Console.ReadLine();
            }

            int contador = 0;
            foreach (int num in numeros)
            {
                if (num == numeroVerificar)
                    contador++;
            }

            Console.WriteLine($"El número {numeroVerificar} aparece {contador} veces en el arreglo.");
        }
    }
}
