using System;

namespace Salarios
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Salarios.Datos op = new Salarios.Datos();
            op.Ejecutar();

            Console.WriteLine("\nPresiona una tecla para salir...");
            Console.ReadKey();
        }
    }
}
