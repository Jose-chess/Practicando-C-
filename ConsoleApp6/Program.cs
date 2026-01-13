using System.Net.Http.Json;
using System.Numerics;

namespace ConsoleApp6
{
    internal class Program
    
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Ingresa la base: ");
            int numBase = Convert.ToInt32(Console.ReadLine()!);

            Console.WriteLine("Ingresa el exponente: ");
            int numExponente = Convert.ToInt32(Console.ReadLine()!);

            int resultado = MiPow(numBase, numExponente);
            Console.WriteLine($"La base {numBase} elevado a {numExponente} es igual a {resultado}");
        }

        static int MiPow(int numBase, int numExponente)
        {
            int resultado = 1;

            for (int i = 0; i < numExponente; i++)
            {
                resultado *= numBase;
            }
            return resultado;
        }
        /*
        {
            Console.WriteLine("Nombre del conductor: ");
            string nombreConductor = Console.ReadLine()!;

            Console.WriteLine("Velocidad registrada por el radar (km/h): ");
            double velocidadRadar = Convert.ToDouble(Console.ReadLine()!);

            string tipo = DeterminarTipo(velocidadRadar);
            double multa = CalcularMulta(tipo);

            MostrarResumen(nombreConductor, velocidadRadar, tipo, multa);
        }

        static string DeterminarTipo(double velocidad)
        {
            if (velocidad <= 60)
                return "Sin infraccion";
            else if (velocidad <= 70)
                return "Leve";
            else if (velocidad <= 100)
                return "Grave";
            else
                return "Muy grave";
        }

        static double CalcularMulta(string tipo)
        {
            double monto = 0;
            switch (tipo)
            {
                case "Leve":
                    monto = 1500;
                    break;
                case "Grave":
                    monto = 3000;
                    break;
                case "Muy grave":
                    monto = 5000;
                    break;
                default:
                    monto = 0;
                    break;
            }
            return monto;
        }

        static void MostrarResumen(string nombreConductor, double velocidadRadar, string tipo, double multa)
        {
            Console.WriteLine("\n===== Resumen de la infraccion =====\n");
            Console.WriteLine($"Conductor: {nombreConductor}");
            Console.WriteLine($"Velocidad registrada: {velocidadRadar} km/h");
            Console.WriteLine($"Tipo de infraccion: {tipo}");
            Console.WriteLine($"Monto a pagar: {multa} pesos");
        }
        /*
        {
            double[] notas = new double[5];

            for (int i = 0; i < 5; i++)
            {
                Console.WriteLine($"Ingrese la nota numero {i + 1}: ");
                notas[i] = Convert.ToDouble(Console.ReadLine()!);
            }

            double promedio = CalcularPromedio(notas);

            MostrarResultado(promedio);
        }

        static double CalcularPromedio(double[] notas)
        {
            double suma = 0;
            for (int i = 0; i< notas.Length; i++)
            {
                suma += notas[i];
            }
            double promedio = suma / notas.Length;
            return promedio;
        }

        static void MostrarResultado(double promedio)
        {
            string estado = (promedio >= 70) ? "Aprobado" : "Reprobado";

            Console.WriteLine("\n===== Resultado Final =====");
            Console.WriteLine($"Promedio: {promedio}");
            Console.WriteLine($"Estado: {estado}");
        }
        /*
        {
            double saldo = 0;
            int opcion;

            do
            {
                Console.WriteLine("\n----- Cajero automático -----\n");
                Console.WriteLine("1.Depositar dinero");
                Console.WriteLine("2.Retirar dinero");
                Console.WriteLine("3.Consultar saldo");
                Console.WriteLine("4.Salir");
                opcion = Convert.ToInt32(Console.ReadLine()!);

                switch (opcion)
                {
                    case 1:
                        Console.WriteLine("Ingrese el monto a depositar: ");
                        double deposito = Convert.ToDouble(Console.ReadLine()!);
                        saldo += deposito;
                        Console.WriteLine($"Has  depositado {deposito} pesos.");
                        break;
                    case 2:
                        Console.WriteLine("Ingrese el monto a retirar: ");
                        double retiro = Convert.ToDouble(Console.ReadLine()!);

                        if (retiro > saldo)
                        {
                            Console.WriteLine("Saldo insuficiente.");
                        }
                        else
                        {
                            Console.WriteLine($"Has retirado {retiro} pesos.");
                        }
                        break;
                    case 3:
                        Console.WriteLine($"Tu saldo actual es de {saldo} pesos.");
                        break;
                    case 4:
                        Console.WriteLine("Gracias por usas este cajero !");
                        break;
                    default:
                        Console.WriteLine("Opción no valida.");
                        break;
                }
            } while (opcion != 4);
        }
        /*
        {
            Console.WriteLine("Ingrese la base: ");
            int numBase = Convert.ToInt32(Console.ReadLine()!);

            Console.WriteLine("Ingrese el exponente: ");
            int numExponente = Convert.ToInt32(Console.ReadLine()!);

            int resultado = MiPow(numBase, numExponente);
            Console.WriteLine($"El resultado de {numBase} ^ {numExponente} es = {resultado}");
        }

        static int MiPow(int numBase, int numExponente)
        {
            int resultado = 1;
            for (int i = 0; i < numExponente; i++)
            {
                resultado *= numBase;
            }
            return resultado;
        }
        /*
        {
            Console.WriteLine("Cuantos numeros quiere ingresar: ");
            int num = Convert.ToInt32(Console.ReadLine()!);

            int[] numeros = new int[num];

            for (int i = 0; i < num; i++)
            {
                Console.WriteLine($"Ingresa el numero {i + 1}: ");
                numeros[i] = Convert.ToInt32(Console.ReadLine()!);
            }

            Console.WriteLine("Que numero quiere buscar en el arreglo?: ");
            int numeroBuscar = Convert.ToInt32(Console.ReadLine()!);

            int cantidad = ContarNumero(numeros, numeroBuscar);

            MostrarResultado(numeroBuscar, cantidad);
        }

        static int ContarNumero(int[] arr, int num)
        {
            int contador = 0;
            for (int i = 0; i < arr.Length; i++)
            {
                if (arr[i] == num)
                    contador++;
            }

            return contador;
        }

        static void MostrarResultado(int num, int cantidad)
        {
            Console.WriteLine($"El nnunmero {num} aparece {cantidad} veces en el arreglo.");
        }


        /*
        {
            Console.WriteLine("Ingrese un numero: ");
            int numero = Convert.ToInt32(Console.ReadLine()!);

            tablaMultiplicar(numero);
        }

        static void tablaMultiplicar(int numero)
        {
            Console.WriteLine($"\nTabla de multiplicar del {numero}:  \n");

            for (int i = 1; i <= 12; i++)
            {
                Console.WriteLine($"{numero} x {i} = {numero * i}");
            }
        }
        /*
        {
            Console.WriteLine("Ingrese un numero N: ");
            int n = Convert.ToInt32(Console.ReadLine());


            int pares = ContarPares(n);

            Console.WriteLine($"Hay {pares} numeros pares entre 1 y {n}.");
        }

        static int ContarPares(int n)
        {
            int contador = 0;
            for (int i = 1; i <= n; i++)
            {
                if (i % 2 == 0)
                {
                    Console.WriteLine(i);
                    contador++;
                }
            }
            return contador;
        }
        /*
        {
            Console.WriteLine("Ingresa un número N: ");
            int num = Convert.ToInt32(Console.ReadLine()!);

            int suma = SumarHastaN(num);
            
            Console.WriteLine($"La suma de los números del 1 al {num} es: {suma}");
        }

        static int SumarHastaN(int num)
        {
            int suma = 0;
            for (int i = 1; i <= num; i ++)
            {
                suma += i;
            }
            return suma;
        }
        /*
        {
            MostrarNumeros();

        }

        static void MostrarNumeros()
        {
            for (int i = 1; i <= 10; i++)
            {
                Console.WriteLine(i);
            }
        }
        /*
        {
            Console.WriteLine("Ingrese la base del triangulo: ");
            double baseTriangulo = Convert.ToDouble(Console.ReadLine()!);

            Console.WriteLine("Ingrese la altura del triangulo: ");
            double alturaTriangulo = Convert.ToDouble(Console.ReadLine()!);

            CalcularAreaTriangulo(baseTriangulo, alturaTriangulo);

            Console.WriteLine($"El área del triángulo es: {CalcularAreaTriangulo(baseTriangulo, alturaTriangulo)}");
        }

        static double CalcularAreaTriangulo(double baseT, double alturaT)
        {
            return (baseT * alturaT) / 2;
        }
        /*
        {
            Console.WriteLine("Ingrese la temperatura en grados Celsius: ");
            double celsius = Convert.ToDouble(Console.ReadLine()!);

            double fahrenheit = ConvertirAFahrenheit(celsius);

            MostrarTemperatura(fahrenheit);
        }

        static double ConvertirAFahrenheit(double celsius)
        {
            return (celsius * 9 / 5) + 32;
        }

        static void MostrarTemperatura(double fahrenheit) 
        {
            Console.WriteLine($"La temperatura en grados Fahrenheit es: {fahrenheit} °F");
        }
        /*
        {
            Console.WriteLine("Ingrese un número entero: ");
            int numero = Convert.ToInt32(Console.ReadLine()!);

            int resultado = Duplicar(numero);

            Console.WriteLine($"El doble de {numero} es {resultado}. ");

        }

        static int Duplicar(int num)
        {
            return num * 2;
        }
        /*    
        {
            Console.WriteLine("Ingrese su nombre: ");
            string nombre = Console.ReadLine()!;

            Saludar     (nombre);
        }

        static void Saludar(string nombre)
        {
            Console.WriteLine($"Hola {nombre}. Bienvenido al programa !");
        }
        /*
        {
            Console.WriteLine("Ingrese el nombre del cliente: ");
            string nombreCliente = Console.ReadLine()!;

            Console.WriteLine("Ingrese el monto de la compra: ");
            double montoCompra = Convert.ToDouble(Console.ReadLine()!);

            double descuento = montoCompra * 0.18;

            double montoFinal = montoCompra - descuento;

            Console.WriteLine("\n----- Factura -----");
            Console.WriteLine($"Cliente: {nombreCliente} ");
            Console.WriteLine($"Monto base: {montoCompra} ");
            Console.WriteLine($"Descuento: {descuento} ");
            Console.WriteLine($"Monto final: {montoFinal} ");
           
        }
        /*
        {
            for (int i = 3; i <= 7; i++)
            {
                Console.WriteLine($"La tabla de multiplicar del {i} es: \n");
                for (int j = 1; j <= 12; j++)
                {
                    Console.WriteLine($"{i} x {j} = {i * j}");
                }
            }
        }
        /*
        {
            Console.WriteLine("Ingrese un número: ");
            int numero = Convert.ToInt32(Console.ReadLine()!);

            if (numero % 2 == 0)
            {
                Console.WriteLine("El número es par.");
            }
            else
            {
                Console.WriteLine("El número es impar.");
            }
        }
        /*
        {
            Console.WriteLine("Ingrese un numero del 1 al 7: ");
            int dia = Convert.ToInt32(Console.ReadLine()!);

            switch (dia)
            {
                case 1:
                    Console.WriteLine("Lunes");
                    break;
                case 2:
                    Console.WriteLine("Martes");
                    break;
                case 3:
                    Console.WriteLine("Miércoles");
                    break;
                case 4:
                    Console.WriteLine("Jueves");
                    break;
                case 5:
                    Console.WriteLine("Viernes");
                    break;
                case 6:
                    Console.WriteLine("Sábado");
                    break;
                case 7:
                    Console.WriteLine("Domingo");
                    break;
                default:
                    Console.WriteLine("Opción no válida.");
                    break;
            }
        }
        /*
        {
            Console.WriteLine("Ingrese su edad: ");
            int edad = Convert.ToInt32(Console.ReadLine()!);

            if (edad >= 18)
            {
                Console.WriteLine("Eres mayor de edad.");
            }
            else
            {
                Console.WriteLine("Eres menor de edad.");
            }
        }
        /*
        {
            Console.WriteLine("Ingrese el nombre del cliente: ");
            string nombreCliente = Console.ReadLine()!;

            Console.WriteLine("Ingrese el monto de la compra: ");
            double montoCompra = Convert.ToDouble(Console.ReadLine()!);

            MostrarFactura(nombreCliente, montoCompra);
        }

        static void MostrarFactura(string nombre, double monto)
        {
            double descuento = 0;

            if (monto > 6200)
            {
                descuento = monto * 0.18;
            }

            double montoFinal = monto - descuento;

            Console.WriteLine("\n----- Factura -----");
            Console.WriteLine($"Cliente: {nombre} ");
            Console.WriteLine($"Monto base: {monto} ");
            Console.WriteLine($"Descuento: {descuento}");
            Console.WriteLine($"Monto final: {montoFinal}");
        }




        /*
        {
            int SumaEnteros = Calcular(3, 5);
            Console.WriteLine($"La suma de los enteros es: {SumaEnteros} ");

            double SumaDecimales = Calcular(10.0, 2.5);
            Console.WriteLine($"La suma de los decimales es: {SumaDecimales} ");

            string SumaTextos = Calcular("Hola", "Mundo");
            Console.WriteLine($"La suma de los textos es: {SumaTextos} ");
        }

         static int Calcular(int a, int b)
         {
            return a + b;
         }

         static double Calcular(double a, double b)
         {
            return a + b;
         }

         static string Calcular(string a, string b)
         {
            return a + " " + b;
         }








        /*
        {
            int[] numeros = { 3, 7, 2, 5, 6 };

            foreach (int numero in numeros)
            {
                if (Espar(numero))
                {
                    Console.WriteLine(numero + " es par. ");
                }
                else
                {
                    Console.WriteLine(numero + " es impar. ");
                }
            }

            static bool Espar (int numero)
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
        }
        /*
        {
            Console.WriteLine("Ingrese el primero número: ");
            int num1 = Convert.ToInt32(Console.ReadLine()!);


            Console.WriteLine("Ingrese el segundo número: ");
            int num2 = Convert.ToInt32(Console.ReadLine()!);

            int total = Suma(num1, num2);
            Console.WriteLine("La suma es: " + total);

            static int Suma(int a, int b)
            {
                int resultado = a + b;
                return resultado;
            }
        }
        /*
        {
            Saludar();
            Console.WriteLine("Programa finalizado.");

            static void Saludar()
            {
                Console.WriteLine("Biemvenido al programa !");
            }
        }
        /*
        {
            string[] nombres = { "Ana", "Luis", "Carlos", "Marta", "Sofía" };

            Console.WriteLine("Lista de nombres: ");

            foreach (string nombre in nombres)
            {
                Console.WriteLine(nombre);
            }

            Console.WriteLine("Fin de la lista.");
        }
        /*
        {
            int numero;
            int suma = 0;

            Console.WriteLine("Ingrese un número (ingrese 0 para finalizar): ");
            numero = Convert.ToInt32(Console.ReadLine()!);

            while (numero != 0)
            {
                suma = suma + numero;
                Console.WriteLine("Ingrese un número (ingrese 0 para finalizar): ");
                numero = Convert.ToInt32(Console.ReadLine()!);
            }

            Console.WriteLine("La suma total es: " + suma);
        }
        /*
        {
            for (int i = 3; i <= 7; i++)
            {
                Console.WriteLine("La tabla de multiplicar del " + i + " es: \n");
                for (int j = 1; j <= 10; j++)
                {
                    int resultado = i * j;
                    Console.WriteLine(i + " x " + j + " = " + resultado + "\n");
                }
            }
        }
        */

        /*
        {
            int numero = 5;

            Console.WriteLine("Tabla de multiplicar del " + numero + ":");

            for (int i = 1; i <= 10; i++)
            {
                int resultado = numero * i;
                Console.WriteLine(numero + " x " + i + " = " + resultado);
            }
        }
        */


        /*
        {
            Console.WriteLine("Ingrese el primer número: ");
            int num1 = Convert.ToInt32(Console.ReadLine()!);

            Console.WriteLine("Ingrese el segundo número: ");
            int num2 = Convert.ToInt32(Console.ReadLine()!);

            int resultado = MiPow(num1, num2);
            Console.WriteLine("El resultado es: " + resultado);
            Console.ReadKey();


            static int MiPow (int baseNum, int exponenteNum)
            {
                int resultado = 1;
                for (int i = 0; i < exponenteNum; i++)
                {
                    resultado *= baseNum;
                }
                return resultado;
            }
        }
        */
        /*
        {
            Console.WriteLine("Ingrese el primer número: ");
            double num1 = Convert.ToDouble(Console.ReadLine()!);

            Console.WriteLine("Ingrese el segundo número: ");
            double num2 = Convert.ToDouble(Console.ReadLine()!);

            Console.WriteLine("Ingrese el tercer número: ");
            double num3 = Convert.ToDouble(Console.ReadLine()!);

            double promedio = CalcularPromedio(num1, num2, num3);

            MostrarResultado(promedio);

            Console.ReadKey();
        }

        static double CalcularPromedio(double a, double b, double c)
        {
            double resultado = (a + b + c) / 3;
            return resultado;
        }

        static void MostrarResultado(double promedio)
        {
            Console.WriteLine("El promedio es: " + promedio);   
        }
        */












            /*
            for (int i = 0; i < 3;  i++)
            {
                Console.WriteLine("Ingrese el primer número: ");
                int numero1 = Convert.ToInt32(Console.ReadLine());

                Console.WriteLine("Ingrese el segundo número: ");
                int numero2 = Convert.ToInt32(Console.ReadLine());

                Console.WriteLine("Seleccione una operación aritmética: +, -, *, /");
                char opcion = char.Parse(Console.ReadLine()!);

                int resultado;

                switch (opcion)
                {
                    case '+':
                        resultado = numero1 + numero2;
                        Console.WriteLine("El resultado de la suma es: " + resultado);
                        break;
                    case '-':
                        resultado = numero1 - numero2;
                        Console.WriteLine("El resultado de la resta es: " + resultado);
                        break;
                    case '*':
                        resultado = numero1 * numero2;
                        Console.WriteLine("El resultado de la multiplicación es: " + resultado);
                        break;
                    case '/':
                        if (numero2 == 0)
                        {
                            Console.WriteLine("Error: División por cero no permitida.");
                        }
                        else
                        {
                            resultado = numero1 / numero2;
                            Console.WriteLine("El resultado de la división es: " + resultado);
                        }
                        break;
                    default:
                        Console.WriteLine("Opción no valida.");
                        break;
                }
                
            }
            */
    }
}
