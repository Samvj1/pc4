using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Text;
using System.Threading.Tasks;
using System.Timers;

namespace ConsoleApp4
{
    internal class Program
    {


        static void Main(string[] args)
        {
            float saldo = 1000;
            int terminar = 0, numerodeintentosfallidos = 0;

            while (terminar == 0)
            {
                int opcionelegida, montoaretirar, montoadepositar;
                string linea;
                Console.Write("\n bienvenido al cajero \n");
                Console.Write("opcion 1 : consultar saldo \n");
                Console.Write("opcion 2 : retirar dinero \n");
                Console.Write("opcion 3 : depositar dinero \n");
                Console.Write("opcion 4 : salir \n");
                Console.Write("elija una opcion \n");
                linea = Console.ReadLine();
                opcionelegida = int.Parse(linea);

                if (opcionelegida == 4)
                {
                    terminar = 8;
                }
                if (opcionelegida == 1)
                {
                    Console.Write("tu saldo es :" + saldo.ToString());
                    Console.Write("\n presione una tecla para continuar");
                    Console.ReadKey();

                }
                if (opcionelegida == 2)
                {
                   
                    if (numerodeintentosfallidos >= 3)
                    {
                        Console.Write("superaste los intentos fallidos , ya no puedes retirar");

                    }
                    else
                    {
                        Console.Write("dinero a retirar : ");
                        linea = Console.ReadLine();
                        montoaretirar = int.Parse(linea);
                        if (montoaretirar > 500 || montoaretirar > saldo || montoaretirar < 0)
                        {
                            Console.Write("monto invalido");
                            numerodeintentosfallidos = numerodeintentosfallidos + 1;
                            Console.Write("\n presione una tecla para continuar");
                            Console.ReadKey();
                        }
                        else
                        {
                            saldo = saldo - montoaretirar;
                            Console.Write("retiro exitoso , tu nuevo saldo es : " + saldo.ToString());
                            Console.Write("\n presione una tecla para continuar");
                            Console.ReadKey();

                        }

                    }
                   

                }
                if (opcionelegida == 3)
                {
                    Console.Write("dinero a depositar : ");
                    linea = Console.ReadLine();
                    montoadepositar = int.Parse(linea);
                    if (montoadepositar > 0)
                    {
                        saldo = montoadepositar + saldo;
                        Console.Write("deposito exitoso, tu nuevo saldo es:" + saldo.ToString());
                        Console.Write("\n presione una tecla para continuar");
                        Console.ReadKey();



                    }
                    else {
                        Console.Write("monto invalido");
                        
                        Console.Write("\n presione una tecla para continuar");
                        Console.ReadKey();
                    }
                }
                if (numerodeintentosfallidos>= 3)
                {
                    Console.Write("se supero el numero de intentos fallidos de retiro");
                }

            }
        }
    }
}
