using System.Diagnostics.CodeAnalysis;

namespace ConsoleApp2
{
    internal class Program
    {
        static void Main(string[] args)
        {

            /*int[] numeros = new int[5];

            int contador = 0;

            Console.WriteLine("Ingrese 5 numeros impares: ");

            while (contador < 5)
            {
                Console.WriteLine($"Numero {contador + 1}");
                int num = int.Parse(Console.ReadLine()!);

                if (num %2 !=0 )
                {
                    numeros[contador] = num;
                    contador++;
                }
                else
                {
                    Console.WriteLine("El numero ingresado es par. Ingrese otro.");
                }*/



            int[] vec = new int[5];

            for (int x = 1; x < 5; x++)
            {
                do
                {
                    Console.WriteLine("Ingrese un numero: ");
                    vec[x] = Convert.ToInt32(Console.ReadLine());
                } while (vec[x] % 2 == 0);
            }
            Console.WriteLine("\n\n\t Vector lleno...");
            


        }
    }
}
