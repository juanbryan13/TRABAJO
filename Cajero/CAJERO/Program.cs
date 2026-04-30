using System;

namespace CajeroAutomatico
{
    class Program
    {
        static void Main(string[] args)
        {
            // Datos simulados
            string dniCorrecto = "12345678";
            string claveCorrecta = "2026";
            double saldo = 1500.00;

            Console.WriteLine("BIENVENIDO AL CAJERO SIDERAL");
            Console.WriteLine("1. Operación con tarjeta");
            Console.WriteLine("2. Operación sin tarjeta");
            Console.Write("Seleccione una opción: ");
            string opcionInicial = Console.ReadLine();

            if (opcionInicial == "1")
            {
                // Validación de DNI
                bool dniValidado = false;
                while (!dniValidado)
                {
                    Console.Write("Ingrese su DNI: ");
                    string dniIngresado = Console.ReadLine();

                    if (dniIngresado == dniCorrecto)
                    {
                        dniValidado = true;
                        Console.WriteLine("DNI Correcto.");
                    }
                    else
                    {
                        Console.WriteLine("DNI incorrecto. Intente de nuevo.");
                    }
                }

                // Validación de Clave
                Console.Write("Ingrese su contraseña: ");
                string claveIngresada = Console.ReadLine();

                if (claveIngresada == claveCorrecta)
                {
                    bool salir = false;
                    while (!salir)
                    {
                        Console.WriteLine("\n--- MENÚ PRINCIPAL ---");
                        Console.WriteLine("1. Ver Saldo");
                        Console.WriteLine("2. Retiro");
                        Console.WriteLine("3. Depósito");
                        Console.WriteLine("4. Salir");
                        Console.Write("Elija una opción: ");
                        
                        string menu = Console.ReadLine();

                        switch (menu)
                        {
                            case "1":
                                Console.WriteLine($"Su saldo actual es: S/ {saldo}");
                                break;
                            case "2":
                                Console.Write("¿Cuánto desea retirar?: ");
                                double montoRetiro = double.Parse(Console.ReadLine());
                                if (montoRetiro <= saldo)
                                {
                                    saldo -= montoRetiro; // Aquí se resta el saldo
                                    Console.WriteLine("Retiro exitoso.");
                                    Console.WriteLine($"Nuevo saldo: S/ {saldo}");
                                }
                                else
                                {
                                    Console.WriteLine("Saldo insuficiente.");
                                }
                                break;

                            case "3":
                                Console.Write("¿Cuánto desea depositar?: ");
                                double montoDeposito = double.Parse(Console.ReadLine());
                                saldo += montoDeposito; // Aquí se suma
                                Console.WriteLine($"Depósito exitoso. Nuevo saldo: S/ {saldo}");
                                break;

                            case "4":
                                salir = true;
                                Console.WriteLine("Gracias por usar el cajero.");
                                break;

                            default:
                                Console.WriteLine("Opción no válida.");
                                break;
                        }
                    }
                }
                else
                {
                    Console.WriteLine("Contraseña incorrecta. Acceso denegado.");
                }
            }
            else
            {
                Console.WriteLine("Función sin tarjeta en mantenimiento.");
            }

            Console.WriteLine("\nPresione cualquier tecla para cerrar...");
            Console.ReadKey();
        }
    }
}