using System.Runtime.InteropServices;
using System.Text.Json.Serialization;

namespace ConsoleApp1
{
    /*struct Producto
    {
        public string nombre;
        public double precio;
        public int cantidad;

        public double CalcularTotal()
        {
            return precio * cantidad;
        }
    }*/
    internal class Program
    {
        static void Main(string[] args)
        {
            /*int vueltas = 0;
            int contador = 0;

            Console.WriteLine("Ingrese 5 numeros: ");
            int numeros = Convert.ToInt32(Console.ReadLine());


            while (vueltas < 5)
            {
                contador = Convert.ToInt32(Console.ReadLine());
                if (contador > 0)
                {
                    Console.WriteLine("El numero postivo es: " + contador);
                }
                vueltas++;
            }*/


            /*for (int primernumero = 1; primernumero <=10; primernumero++)
            {
                Console.WriteLine($"Tabla de multiplicar de {primernumero}");
                for (int segundonumero = 1; segundonumero <=10; segundonumero++)
                {
                    Console.WriteLine($"{primernumero} x {segundonumero} = {primernumero * segundonumero}");
                }
            }*/
           /* Console.WriteLine("Ingrese su nombre: ");
            string nombre = Console.ReadLine();

            Console.WriteLine("Monto de la factura: ");
            int montofactura = Convert.ToInt32(Console.ReadLine());

            double descuento = 0;

            if (montofactura >= 6200)
            {
                descuento = montofactura * 0.20;
            }

            double montofinal = montofactura - descuento;

            Console.WriteLine("\n--- Detalles de la factura ---");
            Console.WriteLine("Cliente: " + nombre);
            Console.WriteLine("Monto de la factura: " + montofactura);

            if (descuento > 0)
            {
                Console.WriteLine("Descuento aplicado: "+ descuento);
            }
            else
            {
                Console.WriteLine("Descuento no aplicado: "+ descuento);
            }

            Console.WriteLine("Monto final a pagar: $" + montofinal);*/

            
            
            
            /*for(int prinum = 3; prinum <= 7; prinum++)
            {
                Console.WriteLine($"Tabla de multiplicar de {prinum}");
                for (int segnum = 1; segnum <= 10; segnum++)
                {
                    Console.WriteLine($"{prinum} x {segnum} = {prinum * segnum} ");
                }
            }*/
            
            
            
            
            /*Console.WriteLine("Ingrese su nombre: ");
            string nombre = Console.ReadLine();

            Console.WriteLine("Ingrese el monto de la factura: ");
            double monto = Convert.ToDouble(Console.ReadLine());

            double descuento = 0;

            if (monto >= 6200)
            {
                descuento = monto * 0.20;
            }

            double montototal = monto - descuento;

            Console.WriteLine("\n--- Detalles de la factura ---");
            Console.WriteLine("Cliente " + nombre);
            Console.WriteLine("Monto de la factura: $" + monto);

            if (descuento > 0)
            {
                Console.WriteLine($"Descuento aplicado {descuento}");
            }
            else
            {
                Console.WriteLine($"Descuento no aplicado {descuento}");
            }

            Console.WriteLine("Monto final a pagar: $" + montototal);*/
            
            







            /*for (int primernum = 3; primernum <= 7; primernum++)
            {
                Console.WriteLine($"Tabla de multiplica de {primernum}");
                for (int segundonum= 1; segundonum <= 10; segundonum++)
                {
                    int resultado = 0;
                    Console.WriteLine($"{primernum} x {segundonum} = {primernum * segundonum} ");
                }
            }*/



            /*decimal saldo = 1000m;
            int opcion;
            do
            {
                Console.WriteLine("Menu de opciones");
                Console.WriteLine("1. Consultar saldo");
                Console.WriteLine("2. Depositar dinero");
                Console.WriteLine("3. Retirar dinero");
                Console.WriteLine("4. Salir");
                Console.WriteLine("Elige una opcion");
                opcion = Convert.ToInt32(Console.ReadLine());

                switch (opcion)
                {
                    case 1:
                        Console.WriteLine($"Su saldo actual es {saldo:C}");
                        break;
                    case 2:
                        Console.WriteLine("Ingrese el monto a depositar.");
                        decimal deposito = Convert.ToDecimal(Console.ReadLine());
                        if (deposito > 0)
                        {
                            saldo += deposito;
                            Console.WriteLine($"Su nuevo saldo es {saldo:C}");
                        }
                        else
                        {
                            Console.WriteLine("Monto invalido.");
                        }
                        break;
                    case 3:
                        Console.WriteLine("Ingrese el monto a retirar: ");
                        decimal retiro = Convert.ToDecimal(Console.ReadLine());

                        if (retiro > saldo)
                        {
                            Console.WriteLine("Fondos infuficientes.");
                        }
                        else if (retiro < 0)
                        {
                            Console.WriteLine("Monto invalido");
                        }
                        else
                        {
                            saldo -= retiro;
                            Console.WriteLine($"Retiro exitoso. Nuevo saldo {saldo:C}.");
                        }
                        break;
                    case 4:
                        Console.WriteLine("Saliendo...");
                        break;

                    default:
                        Console.WriteLine("Tecla invalida.");
                        break;
                }
            } while (opcion != 4);*/



            /*int mayores = 0;
            int menores = 0;

            for (int i = 1; i <=5; i++)
            {
                Console.WriteLine($"Ingrese la edad de la persona {i}");
                int edad = Convert.ToInt32(Console.ReadLine());

                if (edad >= 18)
                {
                    mayores++;
                }
                else
                {
                    menores++;
                }
            }

            Console.WriteLine($"\nCantidad de mayores: {mayores}");
            Console.WriteLine($"\nCantidad de menores: {menores}");*/
            
            /*Console.WriteLine("Ingrese un numero: ");
            int numero = Convert.ToInt32(Console.ReadLine());

            bool esPrimo = true;

            for (int i = 2; i < numero; i++)
            {
                if (numero % i == 0)
                {
                    esPrimo = true;
                    break;
                }
            }

            if (esPrimo)
            {
                Console.WriteLine($"{numero} es un numero primo.");
            }
            else
            {
                Console.WriteLine($"{numero} no es un numero primo.");
            }*/

            
            /*Console.WriteLine("Ingrese una nota entre 0 y 100: ");
            int nota = Convert.ToInt32(Console.ReadLine());

            while (nota < 0 || nota > 100)
            {
                Console.WriteLine("Nota invalida. Ingrese una nota entre 0 y 100: ");
                nota = Convert.ToInt32(Console.ReadLine());
            }

            if (nota >= 70 )
            {
                Console.WriteLine("Aprobado.");
            }
            else
            {
                Console.WriteLine("Reprobado.");
            }*/


            /*Console.WriteLine("Escriba una frase: ");
            string frase = Console.ReadLine();

            int contador = 0;

            foreach (char letra in frase)
            {
                if ( letra == 'a' || letra == 'A')
                {
                    contador++;
                }
            }
            Console.WriteLine($"La letra 'a' o 'A', aparece {contador} veces en la frase.");*/


            /*string contraseña;

            do
            {
                Console.WriteLine("Ingrese la contraseña: ");
                contraseña = Console.ReadLine();

                if (contraseña != "segura123")
                {
                    Console.WriteLine("Contraseña incorrecta");
                }
            } while (contraseña != "segura123");

            Console.WriteLine("Contraseña Correcta");*/

            /*Console.WriteLine("Ingrese un numero (1 - 12):" );
            int num = Convert.ToInt32(Console.ReadLine());

            if (num < 1 || num > 12)
            {
                Console.WriteLine("No es valido");
            }
            else
            {
                Console.WriteLine($"Tabla de multiplicar del {num}: ");

                for (int i = 1; i <= 12; i++)
                {
                    Console.WriteLine($"{num} x {i} = {num * i}");
                }
            }*/



            /*for (int i = 1; i <= 50; i++)
            {
                if (i % 2 == 0)
                {
                    Console.WriteLine(i);
                }
            }*/

            /*int numero;
            int suma = 0;

            Console.WriteLine("Ingese numeros para sumar (0 para terminar): ");
            numero = Convert.ToInt32(Console.ReadLine());

            while (numero != 0)
            {
                suma += numero;
                Console.WriteLine("Ingrese otro numero (o cero para terminar): ");
                numero = Convert.ToInt32(Console.ReadLine());
            }

            Console.WriteLine($"La suma total de los numeros ingresados es: {suma}");*/





            /*int contador = 1;
            int positivos = 0;
            int negativos = 0;

            while (contador <= 10)
            {
                Console.WriteLine($"Ingrese el #{contador}: ");
                int numero = Convert.ToInt32(Console.ReadLine());

                if (numero >= 0)
                {
                    positivos++;
                }
                else if (numero < 0)
                {
                    negativos++;
                }

                contador++;
            }

            Console.WriteLine($"\nCantidad de numeros positivos: {positivos}");
            Console.WriteLine($"\nCantidad de numeros negativos: {negativos}");*/





            /*for (int i = 28; i >= 1; i--)
            {
                Console.WriteLine(i);
            }*/


            /*int vueltas = 0;
            int contador = 0;

            Console.WriteLine("Ingrese 5 numero: ");

            while (vueltas < 5)
            {
                contador = Convert.ToInt32(Console.ReadLine());
                if (contador > 0)
                {
                    Console.WriteLine("El numero positivo es: " + contador);
                }
                vueltas++;
            }*/



            /*Console.WriteLine("Ingrese su nombre: ");
            string nombre = Console.ReadLine();

            Console.WriteLine("Ingrese el monto de la factura: ");
            double montofactura = Convert.ToDouble(Console.ReadLine);

            double descuento = 0;

            if (montofactura > 62000)
            {
                descuento = montofactura * 0.20;
            }

            double montofinal = montofactura - descuento;

            Console.WriteLine("\n--- Detalle de la factura ---");
            Console.WriteLine("Cliente: " + nombre);
            Console.WriteLine("Monto de la factura: $" + montofactura);

            if (descuento > 0)
            {
                Console.WriteLine("Descuento aplicado.");
            }
            else
            {
                Console.WriteLine("Descuento no aplicado.");
            }

            Console.WriteLine("Monto finala a pagar: $" + montofinal);*/



            /*for (int primerNum = 3; primerNum < 7; primerNum ++)
             {
                 Console.WriteLine($"\nTabla de multiplicar del {primerNum}: ");

                 for (int segundoNum = 0; segundoNum < 10; segundoNum++)
                 {
                     int resultado = 0;
                     Console.WriteLine($"{primerNum} x {segundoNum} = {resultado} ");
                 }
             }*/

            /*Console.WriteLine("Ingrese su edad: ");
            int edad = Convert.ToInt32(Console.ReadLine());

            if (edad >= 18)
            {
                Console.WriteLine("Es mayor de edad.");
            }
            else
            {
                Console.WriteLine("Es meno de edad.");
            }*/

            /*double suma = 0;
            int cantidad = 5;

            for (int i = 1; i <= cantidad; i++)
            {
                Console.WriteLine($"Ingrese la calificacion #{i}: ");
                double calificacion = Convert.ToDouble(Console.ReadLine());
                suma += calificacion;
            }

            double promedio = suma / cantidad;
            Console.WriteLine($"\nEl promedio es: {promedio}");

            if (promedio >= 70)
            {
                Console.WriteLine("Aprobo");
            }
            else
            {
                Console.WriteLine("Reprobo");
            }*/



            /*Console.WriteLine("Ingrese su nombre: ");
            string nombre = Console.ReadLine();

            Console.WriteLine("Ingrese su edad: ");
            int edad = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Ingrese su salario: ");
            double salario = Convert.ToDouble(Console.ReadLine());

            if (edad >= 18 && salario >= 20000)
            {
                Console.WriteLine("Buen sueldo.");
            }
            else
            {
                Console.WriteLine("sueldo promedio.");
            }*/


            /*int contar = 0;
             int numero = 1;

             while (numero <= 50)
             {
                 if (numero % 2 == 0)
                 {
                     contar++;
                 }
                 numero++;
             }

             Console.WriteLine("Cantidad de numeros par del 1 al 50: " + contar); */


            /*int suma = 0;

            for (int i = 1; i <= 100; i++)
            {
                suma += i;
            }

            Console.WriteLine("La suma de los numeros de 1 al 100 es: " + suma);*/

            /*string[] nombres = { "jose", "ana", "luis", "ramon", "maria" };
            foreach (string n in nombres)
            {
                Console.WriteLine(n);
            }*/



            /*int edad;

            do
            {
                Console.WriteLine("Ingrese una edad negativa para salir.");
                edad = Convert.ToInt32(Console.ReadLine());
            }
            while (edad >= 0);

            Console.WriteLine("Programa finalizado");*/


            /*int contraseña = 1234;
             Console.WriteLine("Ingrese su contraseña: ");
             contraseña = Convert.ToInt32(Console.ReadLine());

             while (contraseña != 1234)
             {
                 Console.WriteLine("Contraseña incorrecta, intente de nuevo: ");
                 contraseña = Convert.ToInt32(Console.ReadLine());
             }*/


            /*Console.WriteLine("Ingrese un numero: ");
            int numero = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine($"Tabla de multiplicar del: {numero}");

            for (int i = 1; i <= 10; i++)
            {
                int resultado = numero * i;
                Console.WriteLine($"{numero} x {i} = {resultado}");
            }*/


            /*/for (int i = 1; i <= 20; i++)
            {
                Console.WriteLine(i);
            }*/


            /*Console.WriteLine("\tMenu");
            Console.WriteLine("\t1. Cafe");
            Console.WriteLine("\t2. Te");
            Console.WriteLine("\t3. Jugo");

            Console.WriteLine("\tIngrese una opcion: ");
            int opcion = Convert.ToInt32(Console.ReadLine());

            switch (opcion)
            {
                case 1:
                    Console.WriteLine("\tUsted ha seleccionado Cafe");
                    break;
                case 2:
                    Console.WriteLine("\tUsted ha seleccionado Te");
                    break;
                case 3:
                    Console.WriteLine("\tUsted ha seleccionado Jugo");
                    break;
                default:
                    Console.WriteLine("\tOpcion invalida");
                    break;
            }*/



            /*Console.WriteLine("Ingrese un numero del 1 al 7: ");
            int dia = Convert.ToInt32(Console.ReadLine());

            switch (dia)
            {
                case 1:
                    Console.WriteLine("Lunes");
                    break;
                case 2:
                    Console.WriteLine("Martes");
                    break;
                case 3:
                    Console.WriteLine("Miercoles");
                    break;
                case 4:
                    Console.WriteLine("Jueves");
                    break;
                case 5:
                    Console.WriteLine("Viernes");
                    break;
                case 6:
                    Console.WriteLine("Sabado");
                    break;
                case 7:
                    Console.WriteLine("Domingo");
                    break;
                default:
                    Console.WriteLine("Numero invalido");
                    break;

            }*/


            /*int num1;

            Console.WriteLine("Ingrese el primer numero: ");
            num1 = Convert.ToInt32(Console.ReadLine());

            string resultado = (num1 % 2 == 0) ? "El numero es par" : "El numero es impar";

            Console.WriteLine(resultado);*/


            /*Console.WriteLine("Ingrese la nota: ");
              int nota = Convert.ToInt32(Console.ReadLine());

              if (nota >= 90)
              {
                  Console.WriteLine("Excelente");
              }
              else if (nota >= 70)
              {
                  Console.WriteLine("Aprobado");
              }
              else
              {
                  Console.WriteLine("Reprobado");
              }*/



            /*int edad;

            Console.WriteLine("Ingrese la edad: ");
            edad = Convert.ToInt32(Console.ReadLine());

            if ( edad > 18)
            {
                Console.WriteLine("Es mayor de edad.");
            }
            else
            {
                Console.WriteLine("Es menor de edad.");
            }*/






            /*int edad;

            Console.WriteLine("Ingrese la edad: ");
            edad = Convert.ToInt32(Console.ReadLine());

            if (edad > 18 && edad < 60)
            {
                Console.WriteLine("Es mayor de 18 años y es menor de 60.");
                if (!(edad % 2 == 0))
                {
                    Console.WriteLine("La edad es impar.");
                }
            }*/







            /*int num1, num2;

            Console.WriteLine("Ingrese el primer numero: ");
            num1 = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Ingrese el segundo numero: ");
            num2 = Convert.ToInt32(Console.ReadLine());

            if (num1 > num2)
            {
                Console.WriteLine($"El numero {num1} es mayor que {num2}");
                Console.WriteLine();
            }
            if (num2 > num1)
            {
                Console.WriteLine($"El numero {num2} es mayor que {num1}");
                Console.WriteLine();
            }*/




            /*int x = 10;

            Console.WriteLine("El valor inicial de x es: " + x);

            x += 5;
            x *= 2;
            x -= 4; 

            Console.WriteLine("El valor final de x es: " + x);
            Console.ReadLine();*/



            /*int num1, num2, suma, resta, multiplicacion, division, modulo;

            Console.WriteLine("Ingrese el primer numero: ");
            num1 = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Ingrese el segundo numero: ");
            num2 = Convert.ToInt32(Console.ReadLine());

            suma = num1 + num2;
            resta = num1 - num2;
            multiplicacion = num1 * num2;
            division = num1 / num2;
            modulo = num1 % num2;

            Console.WriteLine($"La suma es: {suma}, la resta es: {resta}, la multiplicacion es: {multiplicacion}, la division es: {division}, el modulo es: {modulo}");*/


            /*char letra;
            string nombre;

            Console.WriteLine("Ingrese una letra: ");
            letra = Convert.ToChar(Console.ReadLine());

            Console.WriteLine("Ingrese su nombre: ");
            nombre = Console.ReadLine();

            Console.WriteLine($"la letra ingresada es: {letra} y su nombre es: {nombre}");*/

            /*Producto p;

            Console.WriteLine("Ingrese el nombre del producto: ");
            p.nombre = Console.ReadLine();

            Console.WriteLine("Igrese el precio del producto: ");
            p.precio = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("Ingrese la cantidad del producto: ");
            p.cantidad = Convert.ToInt32(Console.ReadLine());

            double total = p.CalcularTotal();

            Console.WriteLine($"Los productos {p.nombre} valen {total} ");*/

            /*int salario;
            int mesesTrabajados;
            int totalGanado;

            Console.WriteLine("Ingrese su salario mensual: ");
            salario = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Ingrese los meses trabajados: ");
            mesesTrabajados = Convert.ToInt32(Console.ReadLine());

            totalGanado = salario * mesesTrabajados;

            Console.WriteLine($"El total ganado es: {totalGanado:C}");*/



            /*string nombre;
            int edad;
            double altura;
            bool activo;

            Console.WriteLine("Ingrese su nombre: ");
            nombre = Console.ReadLine();

            Console.WriteLine("Ingrese su edad: ");
            edad = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Ingrese su altura: ");
            altura = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("Ingrese si esta activo (true/false): ");
            activo = Convert.ToBoolean(Console.ReadLine());

            Console.WriteLine($"Nombre: {nombre}, Edad: {edad}, Altura: {altura}, Activo: {activo}");*/
        }
    }
}
