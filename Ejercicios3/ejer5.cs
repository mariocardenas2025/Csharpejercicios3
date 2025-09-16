
using System;

namespace Ejercicios3
{
    public static class OrdenarCalificaciones
    {
        public static void Run()
        {
            const int numEstudiantes = 7;
            double[] calificaciones = new double[numEstudiantes];

            // Ingresar calificaciones
            for (int i = 0; i < numEstudiantes; i++)
            {
                Console.Write($"Ingrese la calificación del estudiante {i + 1}: ");
                while (!double.TryParse(Console.ReadLine(), out calificaciones[i]))
                {
                    Console.Write("Entrada inválida. Ingrese un número válido: ");
                }
            }

            // Ordenar el arreglo
            Array.Sort(calificaciones);

            // Mostrar calificaciones ordenadas
            Console.WriteLine("\nCalificaciones ordenadas de menor a mayor:");
            foreach (double calificacion in calificaciones)
            {
                Console.WriteLine(calificacion);
            }
        }
    }
}
