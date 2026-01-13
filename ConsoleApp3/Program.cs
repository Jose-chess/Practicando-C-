namespace ConsoleApp3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Ingrese el numero de estudiantes: ");
            int cantidad = Convert.ToInt32(Console.ReadLine());

            double[] notas = new double[cantidad];
            int aprobados = 0;
            int reprobados = 0;
            double suma = 0;

            for (int i = 0; i < cantidad; i++)
            {
                Console.WriteLine($"Ingrese la nota del estudiante {i + 1}: ");
                notas[i] = Convert.ToDouble(Console.ReadLine()!);
                suma += notas[i];

                if (notas[i] >= 70)
                {
                    aprobados++;
                }
                else
                {
                    reprobados++;
                }
            }

            double promedio = suma / cantidad;

            Console.WriteLine("Resultados");
            Console.WriteLine($"Promedio del grupo: {promedio}");
            Console.WriteLine($"Cantidad de estudiantes aprobados: {aprobados}");
            Console.WriteLine($"Cantidad de estudiantes reprobados: {reprobados}");


            /*double[] ventas = new double[7];
            string[] dias = { "Lunes", "Martes", "Miercoles", "Jueves", "Viernes", "Sabado", "Domingo" };

            Console.WriteLine("Reporte de las ventas realizadas en la semana");

            for (int i = 0; i < 7; i++)
            {
                Console.WriteLine($"Ingrese las ventas realizadas del {dias[i]}: ");
                ventas[i] = double.Parse(Console.ReadLine()!);
            }

            double totalventas = 0;
            double mayorventa = ventas[0];
            double menorventa = ventas[0];
            int diamayor = 0, diamenor = 0;

            for (int i = 0; i < 7; i++)
            {
                totalventas += ventas[i];

                if (ventas[i] > mayorventa)
                {
                    mayorventa = ventas[i];
                    diamayor = i;
                }
                if (ventas[i] < menorventa)
                {
                    menorventa = ventas[i];
                    diamenor = i;
                }
            }

            double promedioventas = totalventas / 7;

            Console.WriteLine("Resultados");
            Console.WriteLine($"Total de ventas en la semana: {totalventas:C}");
            Console.WriteLine($"Promedio de ventas diarias: {promedioventas:C}");
            Console.WriteLine($"Dia con mayor venta: {dias[diamayor]} con un monto de {mayorventa:C}");
            Console.WriteLine($"Dia con menor venta: {dias[diamenor]} con un monto de {menorventa:C}");*/



            /*double suma = 0;
            int[] arreglo = new int[5];

            Console.WriteLine("Ingrese las 5 notas: ");


            for (int i = 0; i < 5; i++)
            {
                Console.WriteLine($"Nota: {i + 1}");
                arreglo[i] = int.Parse(Console.ReadLine());
                suma += arreglo[i];
            }

            double promedio = suma / 5;

            Console.WriteLine($"El promedio es: {promedio}");

            if (promedio >= 70)
            {
                Console.WriteLine("Aprobados.");
            }
            else
            {
                Console.WriteLine("Reprobados.");
            }*/



            /*Console.WriteLine("Ingrese el precio: ");
            double precio = Convert.ToDouble(Console.ReadLine());

            double descuento = 0;

            if (precio  < 100)
            {
                Console.WriteLine("Descuento no aplicado");
            }
            else if ( precio <= 500)
            {
                descuento = precio * 0.18;
            }
            else
            {
                descuento = precio * 0.20;
            }

            Console.WriteLine($"EL precio base es: {precio:C}");
            Console.WriteLine($"El descuento es: {descuento:C}");
            Console.WriteLine($"El precio final es: {(precio - descuento):C}");*/





            /*Console.WriteLine("Cuantos productos va a comprar: ");
            int productos = Convert.ToInt32(Console.ReadLine());

            double subtotal = 0;
            var nombres = new List<string>();

            for (int i = 1; i <= productos; i++)
            {
                Console.WriteLine($"Producto numero {i}");
                Console.WriteLine("Nombre: ");
                string nombre = Console.ReadLine();
                nombres.Add(nombre);


                Console.WriteLine("Precio unitario: ");
                double precio = Convert.ToDouble(Console.ReadLine());

                Console.WriteLine("Cantidad: ");
                int cantidad = Convert.ToInt32(Console.ReadLine());

                double totalProductos = precio * cantidad;
                subtotal += totalProductos;
            }

            double itibis = subtotal * 0.18;
            double total = subtotal + itibis;

            Console.WriteLine("\n\tResumen de compra.");
            Console.WriteLine($"\n\tArticulos: {string.Join(", ", nombres)}");
            Console.WriteLine($"\n\tSubtotal: {subtotal:C}");
            Console.WriteLine($"\n\tItibis (18%): {itibis:C}");
            Console.WriteLine($"\n\tTotal a pagar: {total:C}"); */
        }
    }
}
