using System.ComponentModel;
using System.Runtime.Serialization.Formatters;

namespace ConsoleApp5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Ingrese la base: ");
            int Base = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Ingrese el exponente: ");
            int Exponente = Convert.ToInt32(Console.ReadLine());
            int Resultado = Mipow(Base, Exponente);
            Console.WriteLine($"La base {Base} elevado al exponente {Exponente} es igual a {Resultado}");
        }

        static int Mipow (int Base, int Exponente)
        {
            int Resultado = 1;
            for (int i = 0; i < Exponente; i++)
            {
                Resultado *= Base;
            }
            return Resultado;

        }
    }
}
