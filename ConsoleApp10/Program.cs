namespace ConsoleApp10
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Ingrese el nombre del cliente: ");
            string nombre = Console.ReadLine()!;

            Console.WriteLine("Ingrese el monto de la compra: ");
            double monto = Convert.ToDouble(Console.ReadLine()!);

            double descuento = 0;

            if (monto > 4500)
            {
                descuento = monto * 0.05;
            }
            else if ( monto < 4500)
            {
                descuento = monto * 0.08;
            }

            double total = monto - descuento;

            Console.WriteLine("Factura");
            Console.WriteLine($"Cliente: {nombre}");
            Console.WriteLine($"Monto de la compra: {monto:F2}");
            Console.WriteLine($"Descuento aplicado: {descuento:F2}");
            Console.WriteLine($"Total a pagar: {total:F2}");
        }
    }
}
