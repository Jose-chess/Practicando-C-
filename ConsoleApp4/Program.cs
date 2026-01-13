using System;
 class Program
{
    static void Main()
    {
        Console.WriteLine("Ingrese el nombre del producto: ");
        string nombreProducto = Console.ReadLine()!;

        Console.WriteLine("Ingrese el precio base del producto: ");
        decimal precioBase = decimal.Parse(Console.ReadLine()!);

        Console.WriteLine("Ingrese el porcentaje del descuento (sin el simbolo %): ");
        decimal porcentajeDescuento = decimal.Parse(Console.ReadLine()!);

        decimal descuento = CalcularDescuento(precioBase, porcentajeDescuento);
        decimal precioFinal = CalcularPrecioFinal(precioBase, descuento);

        MostrarResultado(nombreProducto, descuento, precioFinal);
    }

    static decimal CalcularDescuento(decimal precioBase, decimal porcentajeDescuento)
    {
        return precioBase * (porcentajeDescuento / 100);
    }

    static decimal CalcularPrecioFinal(decimal precioBase, decimal descuento)
    {
        return precioBase - descuento;
    }

    static void MostrarResultado(string nombreProducto, decimal descuento, decimal precioFinal)
    {
        Console.WriteLine($"Producto: {nombreProducto}");
        Console.WriteLine($"Descuento: {descuento:C2}");
        Console.WriteLine($"Precio Final: {precioFinal:C2}");
    }
}
  
        
 

