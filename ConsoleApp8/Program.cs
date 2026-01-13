using System.Globalization;
using System.Numerics;
using System.Threading.Tasks.Dataflow;

namespace ConsoleApp8
{
    
        internal class Program
        {



        static void Main(string[] args) 
        { 
            
        }
            /*
            {
                Persona[] personas = new Persona[3];

                for (int i = 0; i < personas.Length; i++)
                {
                    Console.WriteLine($"Ingrese el nombre de la persona {i + 1}: ");
                    personas[i].Nombre = Console.ReadLine()!;

                    Console.WriteLine($"Ingrese la edad de la persona {i + 1}: ");
                    personas[i].Edad = Convert.ToInt32(Console.ReadLine()!);
                }

                Console.WriteLine("\nPersonas ingresadas:");
                for (int i = 0; i < personas.Length; i++)
                {
                    bool esMayor = EsMayorEdad(personas[i].Edad); 
                    string mensaje = esMayor ? "mayor de edad" : "menor de edad";

                    Console.WriteLine($"{personas[i].Nombre} tiene {personas[i].Edad} años y es {mensaje}.");
                }
            }

            
            static bool EsMayorEdad(int edad)
            {
                return edad >= 18;
            }
        }
    

    /*
    {
        int[] numero = new int[5];

        int suma = 0;
        int pares = 0;
        int impares = 0;


        for (int i = 0; i < numero.Length; i++)
        {
            Console.WriteLine($"Ingrese el número {i + 1}: ");
            numero[1] = Convert.ToInt32(Console.ReadLine()!);

            suma += numero[i];

            if (numero[i] % 2 == 0)
                pares++;
            else
                impares++;

        }

        Console.WriteLine($"La suma de los números ingresados es: {suma}");
        Console.WriteLine($"Cantidad de numeros pares: {pares}");
        Console.WriteLine($"Cantidad de números impares: {impares}");
    }





    /*
    {
        Console.WriteLine("Dijite el numero de la tabla que desea saber: ");
        int numero = Convert.ToInt32(Console.ReadLine()!);

        tablaMultiplicar(numero);
    }

    static void tablaMultiplicar(int numero)
    {
        for (int i = 1; i <= 12; i++)
        {
            Console.WriteLine($"{numero} x {i} = {numero * i}");
            int resultado = numero * i;
        }
    }
    /*
    {
        Console.WriteLine("Dijite su edad: ");
        int edad = Convert.ToInt32(Console.ReadLine()!);

        bool resultado = esMayorDeEdad(edad);

        Console.WriteLine($"Es mayor de edad ?: {resultado}");
    }

    static bool esMayorDeEdad(int edad)
    {
        return (edad >= 18) ? true : false;
    }

    /*
    {
        Console.WriteLine("Ingrese el nombre del comprador: ");
        string nombre = Console.ReadLine()!;

        Console.WriteLine("Ingrese el monto de la compra: ");
        double monto = Convert.ToDouble(Console.ReadLine()!);

        double descuento = calcularDescuento(monto);
        double total = montoFinal(monto, descuento);

        Console.WriteLine($"Nombre del comprador: {nombre}");
        Console.WriteLine($"Monto de la compra: ${monto:F2}");
        Console.WriteLine($"Descuento aplicado: ${descuento:F2}");
        Console.WriteLine($"Monto final a pagarL ${total:F2}");

    }

    static double calcularDescuento(double monto)
    {
        double descuento = 0;
        if (monto >= 6200)
        {
            descuento = monto * 0.20;
            double montoFinal = monto - descuento;
        }
        return descuento;
    }

    static double montoFinal(double monto, double descuento)
    {
        double total = monto - descuento;
        return total;
    }

    /*
    {
        string[] nombres = new string[5];

        for(int i = 0; i < nombres.Length; i++)
        {
            Console.WriteLine($"Ingrese el nombre {i + 1}: ");
            nombres[i] = Console.ReadLine()!;
        }
        Console.WriteLine($"Los nombres ingresados son: ");

        for (int i = 0; i < nombres.Length; i++)
        {
            Console.WriteLine(nombres[i]);
        }
    }



    /*
    {
        int suma = 0;
        int numero = 0;

        while (numero <= 100)
        {
            suma += numero;
            numero++;
        }

        Console.WriteLine($"La suma de los números del 1 al 100 es: {suma}");
    }
    /*
    {
        Console.WriteLine("Ingrese el número de la tabla de multiplicar que quiera saber: ");
        int numero = Convert.ToInt32(Console.ReadLine()!);

        for (int i = 1; i <= 12; i++)
        {
            int resultado = numero * i;
            Console.WriteLine($"{numero} x {i} = {resultado}");
        }
    }

    /*
    {
        Console.WriteLine("Ingrese un número: ");
        int numero = Convert.ToInt32(Console.ReadLine()!);

        string resultado = (numero > 0) ? "positivo" : (numero == 0) ? "es cero" : "negativo";

        Console.WriteLine($"El número ingresado es {resultado}.");
    }

    /*
    {
        string continuar;
        do
        {
            Console.WriteLine("Ingrese un número del 1 al 12: ");
            int num = Convert.ToInt32(Console.ReadLine()!);

            switch (num)
            {
                case 1:
                    Console.WriteLine("Enero"); break;
                case 2:
                    Console.WriteLine("Febrero"); break;
                case 3:
                    Console.WriteLine("Marzo"); break;
                case 4:
                    Console.WriteLine("Abril"); break;
                case 5:
                    Console.WriteLine("Mayo"); break;
                case 6:
                    Console.WriteLine("Junio"); break;
                case 7:
                    Console.WriteLine("Julio"); break;
                case 8:
                    Console.WriteLine("Agosto"); break;
                case 9:
                    Console.WriteLine("Sepetiembre"); break;
                case 10:
                    Console.WriteLine("Octubre"); break;
                case 11:
                    Console.WriteLine("Noviembre"); break;
                case 12:
                    Console.WriteLine("Diciembre"); break;
                default:
                    Console.WriteLine("Opción no válida"); break;

            }
            Console.WriteLine("Desea seguir? (si/no): ");
            continuar = Console.ReadLine()!;


        } while (continuar == "si");
        /*
        {
            Console.WriteLine("Ingrese el primero número: ");
            double num1 = Convert.ToInt32(Console.ReadLine()!);

            Console.WriteLine("Ingrese el segundo número: ");
            double num2 = Convert.ToInt32(Console.ReadLine()!);

            double suma = num1 + num2;
            double resta = num1 - num2;
            double multiplicacion = num1 * num2;
            double division = num1 / num2;
            double modulo = num1 % num2;

            Console.WriteLine($"Suma: {suma}");
            Console.WriteLine($"Resta: {resta}");
            Console.WriteLine($"Multiplicación: {multiplicacion}");
            Console.WriteLine($"División: {division}");
            Console.WriteLine($"Modulo: {modulo}");


        }
        /*
        {
            Console.WriteLine("Ingrese su nombre: ");
            string nombre = Console.ReadLine()!;

            Console.WriteLine("Ingrese su edad: ");
            int edad = Convert.ToInt32(Console.ReadLine()!);

            string mensaje = (edad >= 18) ? "Eres mayor de edad" : "Eres menor de edad";

            Console.WriteLine($"Hola {nombre}. {mensaje}");
        }
        /*
        {
            Console.WriteLine("Ingrese su edad: ");
            int edad = Convert.ToInt32(Console.ReadLine()!);

            Console.WriteLine("Ingrese el año actual: ");
            int anioActual = Convert.ToInt32(Console.ReadLine()!);

            int resultado = Edad(edad, anioActual);

            Console.WriteLine($"Tu año de nacimiento es: {resultado}");
        }

        static int Edad(int edad, int anioActual)
        {
            int resultado = anioActual - edad; 
            return resultado;
        }
        /*
        {
            string resultado;
            do
            {
                Console.WriteLine("Ingrese la temperatura en grados Celsius: ");
                double celsius = Convert.ToDouble(Console.ReadLine()!);

                double fahrenheit = ConvertirCelsiusAFahrenheit(celsius);

                Console.WriteLine($"{celsius} grados Celsius son {fahrenheit:F2} grados Fahrenheit.");

                Console.WriteLine("Desea convertir otra temperatura? (Si/No): ");
                resultado = Console.ReadLine()!;

            } while (resultado == "Si");

        }

        static double ConvertirCelsiusAFahrenheit(double celsius)
        {
            return (celsius * 9 / 5) + 32;
        }
        /*
        {
            double[] notas = new double[3];

            for (int i = 0; i < notas.Length; i++)
            {
                Console.WriteLine($"Ingrese la nota número {i + 1}: ");
                notas[i] = Convert.ToDouble(Console.ReadLine()!);
            }

            double promedio = CalcularPromedio(notas);

            Console.WriteLine($"El promedio de las notas es: {promedio:F2}");


            Console.WriteLine(promedio >= 70 ? "Ha aprobado!" : "No ha aprobado.");
        }

        static double CalcularPromedio(double[] notas)
        {
            double suma = 0;

            for (int i = 0; i < notas.Length; i++)
            {
                suma += notas[i];
            }
            return suma / notas.Length;
        }
        /*
        {
            Console.WriteLine("Ingrese el nombre del cliente: ");
            string nombre = Console.ReadLine()!;

            Console.WriteLine("Ingrese el monto de la compra: ");
            double monto = Convert.ToDouble(Console.ReadLine()!);

            (double descuento, double montoFinal) = CalcularDescuento(monto);

            Console.WriteLine($"Nombe: {nombre}");
            Console.WriteLine($"Monto de la compra: ${monto:F2}");
            Console.WriteLine($"Descuento aplicado: ${descuento:F2}");
            Console.WriteLine($"Monto final a pagar: ${montoFinal:F2}");
        }

        static (double, double) CalcularDescuento(double monto)
        {
            double descuento = (monto > 6200) ? monto * 0.20 : 0;

            double montoFinal = monto - descuento;

            return (descuento, montoFinal);
        }
        /*
        {
            int resultado = TablaMultiplicar();
        }

        static int TablaMultiplicar()
        {
            for (int i = 3; i <= 7; i++)
            {
                Console.WriteLine($"La tabla de multiplicar del {i} es: ");
                for (int j = 1; j <= 12; j++)
                {
                    Console.WriteLine($"{i} x {j} = {i * j}");
                }
            }
            return 0;
        }
        /*
        {
            string continuar;
            do
            {
                Console.WriteLine("Ingrese un numero: ");
                int num = Convert.ToInt32(Console.ReadLine()!);

                bool esPar = EsPar(num);

                Console.WriteLine($"{num} es {(esPar ? "par" : "impar")}.");

                Console.WriteLine("Quieres continuar ? (Si/No): ");
                continuar = Console.ReadLine()!;

            } while (continuar == "Si");

        }

        static bool EsPar(int num)
        {
            return (num % 2 == 0) ? true : false;
        }
        /*
        {
            string continuar;
            do
            {
                Console.WriteLine("Dijite un número del 1-7: ");
                char dia = Convert.ToChar(Console.ReadLine()!);

                Dias(dia);

                Console.WriteLine("Quieres continuar ? (Si/No): ");
                continuar = Console.ReadLine()!;


            } while (continuar == "Si");
        }

        static void Dias(char dia)
        {
            switch (dia)
            {
                case '1':
                    Console.WriteLine("Lunes");
                    break;
                case '2':
                    Console.WriteLine("Martes");
                    break;
                case '3':
                    Console.WriteLine("Miercoles");
                    break;
                case '4':
                    Console.WriteLine("Jueves");
                    break;
                case '5':
                    Console.WriteLine("Viernes");
                    break;
                case '6':
                    Console.WriteLine("Sabado");
                    break;
                case '7':
                    Console.WriteLine("Domingo");
                    break;
                default:
                    Console.WriteLine("Opcion no valida");
                    break;
            }
        }
        /*
        {
            string continuar;
            do
            {
                Console.WriteLine("Ingrese su edad: ");
                int edad = Convert.ToInt32(Console.ReadLine()!);

                string resultado = Edad(edad);

                Console.WriteLine($"{resultado}");

                Console.WriteLine("Desea continuar ? Si/No: ");
                continuar = Console.ReadLine()!;


            } while ( continuar == "Si");
        }
        static string Edad(int edad)
        {
            string resultado = (edad >= 18) ? "Es mayor de edad" : "Es menor de edad";
            return resultado;
        }


        /*
        {
            Console.WriteLine("Lista de asistencia de estudiantes");

            Console.WriteLine("Ingrese la cantidad de estudiantes: ");
            int cantidad = Convert.ToInt32(Console.ReadLine()!);

            List<string> presentes = new List<string>();
            List<string> ausentes = new List<string>();

            for (int i = 1; i <= cantidad; i++)
            {
                Console.WriteLine($"Ingrese el nombre del estudiante {i}: ");
                string nombre = Console.ReadLine()!;

                Console.WriteLine($"Esta presente {nombre}? (s/n): ");
                string respuesta = Console.ReadLine()!;

                if (respuesta == "s")
                {
                    presentes.Add(nombre);
                }
                else
                {
                    ausentes.Add(nombre);
                }

            }

            Console.WriteLine("Estudiantes presentes");
            foreach (string estudiante in presentes)
            {
                Console.WriteLine(estudiante);

            }

            Console.WriteLine("Estudiantes ausentes");
            foreach (string estudiante in ausentes)
            {
                Console.WriteLine(estudiante);
            }


        }
        /*
        {
            Console.WriteLine("Ingrese las horas que estuvo ocupando el estacionamiento: ");
            int horas = Convert.ToInt32(Console.ReadLine()!);

            double costo = CalcularParqueo(horas);

            Console.WriteLine($"El costo total del parqueo es: {costo} pesos.");
        }

        static double CalcularParqueo(int horas)
        {
            double costo = 0;

            if (horas <= 0)
            {
                Console.WriteLine("Las horas deben ser mayores a 0.");
                return costo;
            }
            else if (horas == 1 )
            {
                costo = 50;
            }
            else
            {
                costo = 50 + (horas - 1) * 30;
            }
            return costo;

        }

        /*
        {
            Console.WriteLine("Cuantas notas quiere ingresar: ");
            int notas = Convert.ToInt32(Console.ReadLine()!);

            double promedio = CalcularNotas(notas);

            Console.WriteLine($"El promedio de las notas es: {promedio}");

            if (promedio >= 70)
            {
                Console.WriteLine("Ha aprobado!");
            }
            else
            {
                Console.WriteLine("NO ha aprobado.");
            }
        }

        static double CalcularNotas(int notas)
        {
            double suma = 0;

            for (int i = 1; i<= notas; i++)
            {
                Console.WriteLine($"Ingrese la nota {i}: ");
                double nota = Convert.ToDouble(Console.ReadLine()!);
                suma += notas;
            }

            double promedio = suma / notas;
            return promedio;
        }



        /*
        {
            Console.WriteLine("Ingrese el numero de la tabla de multiplicar que quiere saber: ");
            int numero = Convert.ToInt32(Console.ReadLine()!);

            TablaMultiplicar(numero);
        }

        static void TablaMultiplicar(int numero)
        {
            Console.WriteLine($"La tabla de multiplicar del {numero} es: ");

            for (int i = 1; i <= 12; i++)
            {
                int resultado = numero * i;
                Console.WriteLine($"{numero} x {i} = {resultado}");
            }
        }
        */

}
