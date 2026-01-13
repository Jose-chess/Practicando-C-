namespace ConsoleApp7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Ingrese un numero: ");
            int numero = Convert.ToInt32(Console.ReadLine()!);

            bool esPar = EsPar(numero);

            if (esPar)
            {
                Console.WriteLine($"EL numero {numero} es par.");
            }
            else
            {
                Console.WriteLine($"El numero {numero} es impar.");
            }
        }

        static bool EsPar(int numero)
        {
            if (numero % 2 == 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }


        /*
        {
            Console.WriteLine("Ingrese la base: ");
            int numBase = Convert.ToInt32(Console.ReadLine()!);

            Console.WriteLine("Ingrese el exponente: ");
            int numExponente = Convert.ToInt32(Console.ReadLine()!);

            int resultado = MiPow(numBase, numExponente);

            Console.WriteLine($"El resultado de {numBase} ^ {numExponente} = {resultado}");
        }

        static int MiPow(int numBase, int numExponente)
        {
            int resultado = 1;
            for (int i = 1; i <= numExponente; i++)
            {
                resultado *= numBase;
            }
            return resultado;
        }
        */
    }
}
