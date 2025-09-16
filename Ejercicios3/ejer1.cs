
using System;

namespace Ejercicios3
{
    public static class Elementospares
    {
        public static void Run()
        {
            int[] numeros = new int[10];
            Console.WriteLine("Ingrese 10 números enteros:");
            for (int i = 0; i < numeros.Length; i++)
            {
                Console.Write($"Número {i + 1}: ");
                numeros[i] = Convert.ToInt32(Console.ReadLine());
            }

            int sumaPares = 0;
            foreach (int num in numeros)
            {
                if (num % 2 == 0)
                {
                    sumaPares += num;
                }
            }
            Console.WriteLine($"La suma de los números pares es: {sumaPares}");
        }
    }
}
