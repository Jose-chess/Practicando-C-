using System;

namespace Practicando
{
    class Program
    {
        static void Main(string[] args)
        {
            string nombre;
            Console.WriteLine("Ingrese su nombre: ");
            nombre = Console.ReadLine();

            int edad;
            Console.WriteLine("Ingese su edad: ");
            edad = Convert.ToInt32(Console.ReadLine());

            decimal salario;
            Console.WriteLine("Ingrese su salario: ");
            salario = Convert.ToDecimal(Console.ReadLine());

            Console.WriteLine($"Hola {nombre}, tienes {edad} años y tu salario es de {salario:c}.");
            Console.ReadLine();
        }
    }
}