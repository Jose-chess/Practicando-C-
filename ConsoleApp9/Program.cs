namespace ConsoleApp9
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Escriba el nombre del comprador: ");
            string nombre = Console.ReadLine()!;

            Console.WriteLine("Escriba el monto: ");
            double monto = Convert.ToDouble(Console.ReadLine());

            double descuento = 0;

            if (monto <= 6200)
            {
                descuento = monto * 0.20;
            }

            double total = monto - descuento;


            Console.WriteLine($"Nombre: {nombre}");
            Console.WriteLine($"Monto: {monto}");
            Console.WriteLine($"Desvcuento: {descuento}");
            Console.WriteLine($"Total a pagar: {total}");
        }
    }
}
