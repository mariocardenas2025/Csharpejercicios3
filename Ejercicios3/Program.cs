﻿﻿using System;
using System.Collections.Generic;
using Ejercicios3; // Asegúrate de que los ejercicios estén en el mismo namespace o ajusta el using según sea necesario;

namespace Ejercicios3
{
    class Program
    {
        // Mapa número ‒> acción
        static readonly Dictionary<int, Action> _ejercicios = new()
        {
            { 1, Elementospares.Run },
            { 2, Contvocales.Run },
            { 3, Numerosarreglo.Run },
            { 4, CopiarArreglo.Run },
            { 5, OrdenarCalificaciones.Run},
        };

        static void Main(string[] args)
        {
            Console.Clear();
            Console.WriteLine("**********************************************************");
            Console.WriteLine(" ¡Hola! ¡Estos son mis ejercicios de C# :)!");
            Console.WriteLine("**********************************************************");
            Console.Clear();
            Console.WriteLine("Seleccione un ejercicio para ejecutar (1-5):");
            Console.WriteLine("1. Elementos pares en un arreglo");
            Console.WriteLine("2. Contar vocales en una cadena");
            Console.WriteLine("3. Números mayores que un valor dado");
            Console.WriteLine("4. Copiar un arreglo");
            Console.WriteLine("5. Ordenar calificaciones");
            Console.Write("Ingrese el número del ejercicio que desea ejecutar: ");

            if (int.TryParse(Console.ReadLine(), out int n) && _ejercicios.TryGetValue(n, out var accion))
            {
                Console.Clear();
                accion.Invoke();          // Lanza el ejercicio elegido
            }
            else
            {
                Console.WriteLine("Número no válido.");
            }
            Console.WriteLine("Presione '1' para escoger otro ejercicio o cualquier otra tecla para salir.");
            if (Console.ReadKey().Key == ConsoleKey.D1)
            {
                System.Threading.Thread.Sleep(2000); // Espera un segundo para que el usuario vea el mensaje
                Main(args); // Reinicia el programa para permitir la selección de otro ejercicio
            }
            else
            {
                Console.WriteLine("\n¡Gracias por usar el programa! ¡Hasta luego!");
            }
        }
    }
}