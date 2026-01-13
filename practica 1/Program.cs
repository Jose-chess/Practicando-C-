namespace practica_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int num1, num2;
            float resultado;
            char operacion;

            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine("Ingresa el primer numero: ");
                num1 = int.Parse(Console.ReadLine()!);

                Console.WriteLine("Ingresa el segundo numero: ");
                num2 = int.Parse(Console.ReadLine()!);

                Console.WriteLine("Ingrese el caracter de la operacion que desea realizar: ");
                Console.WriteLine("\n+. sumar, \n-. restar,\n* multiplicar.,\n/ dividir.");
                operacion = Char.Parse(Console.ReadLine()!);

                switch (operacion)
                {
                    case '+':
                        resultado = num1 + num2;
                        Console.WriteLine($"Resultado: {resultado}");
                        break;
                    case '-':
                        resultado = num1 - num2;
                        Console.WriteLine($"Resultado: {resultado}");
                        break;
                    case '*':
                        resultado = num1 * num2;
                        Console.WriteLine($"Resultado: {resultado}");
                        break;
                    case '/':
                        if (num2 == 0)
                        {
                            Console.WriteLine("Erro: no se permite dividir entre cero.");
                        }
                        resultado = num1 / num2;
                        Console.WriteLine($"Resultado: {resultado}");
                        break;
                    default:
                        Console.WriteLine("Opcion no valida");
                        break;
             
                }
            }

        }
    }
}
