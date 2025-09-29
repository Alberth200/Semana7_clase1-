using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Semana7_clase1
{
    internal class Program
    {
        static void Main(string[] args)
        {  int opcion;
            do
            {
                Console.Write("Ejercicio 1,2,3,4, 5, 0 para salir: ");
                opcion = int.Parse(Console.ReadLine());
                switch (opcion)
                {
                    case 0: Console.WriteLine("Saliendo....");
                        break;
                    case 1:
                        Ej1();
                        Console.WriteLine();
                        break;
                    case 2:
                        Ej2();
                        Console.WriteLine();
                        break;
                    case 3:
                        Ej3();
                        Console.WriteLine();
                        break;
                    case 4:
                        Ej4();
                        Console.WriteLine();
                        break;
                    case 5:
                        Ej5();
                        Console.WriteLine();
                        break;
                    default:
                        Error();
                        break;
                }
            } while (opcion != 0);
        }
        static void Ej1() { Console.WriteLine("Ejercicio 1: Suma de n impares");
            Console.Write("Valor de n=");
            int n = int.Parse(Console.ReadLine());
            int i = 1;
            int suma = 0;
            int impar = 1;
            while (i <= n)
            {
                Console.WriteLine(impar);
                suma += impar;
                impar += 2;
                i++;
            }
            Console.WriteLine("Suma=" + suma);
        }
        static void Ej2 () { Console.WriteLine("Ejercicio 2: Pedir notas - while");
            int nota = -1;
            while (nota != 0)
            {
                Console.WriteLine("Ingrese nota: ");
                nota=int.Parse(Console.ReadLine());
            } Console.WriteLine("FIN");
        }
        static void Ej3 () { Console.WriteLine("Ejercicio 3");
            int nota;
            do
            {
                Console.WriteLine("Ingrese nota: Pedir notas - while");
                nota=int.Parse(Console.ReadLine());
            } while (nota != 0);
            Console.WriteLine("FIN");
        }
        static void Ej4 () { Console.WriteLine("Ejercicio 4");
            Console.Write("Cantida de elementos: ");
            int n= int.Parse(Console.ReadLine());
            int i = 1;
            int suma = 0, multi=1, mayor=-1, menor = 21;
            while (i<=n)
            {
                Console.WriteLine("Ingrese nota: ");
                int nota = int.Parse(Console.ReadLine());
                suma += nota;
                multi *= nota;
                if (nota > mayor) mayor = nota;
                if (nota < menor) menor = nota;
                i++;
            }
            Console.WriteLine("suma=" + suma);
            Console.WriteLine("Producto=" + multi);
            Console.WriteLine("Promedio=" + (suma / n));
            Console.WriteLine("Mayor=" + mayor);
            Console.WriteLine("Menor=" + menor);
        }
        static void Ej5 () { Console.WriteLine("Ejercicio 5: Serie Fibonacci");
            int ant1 = 1, ant2 = 1, act;
            Console.Write("Cantidad de elementos: ");
            int n = int.Parse(Console.ReadLine());
            int i = 3;
            Console.Write(ant1 + "-" + ant2);
            do
            {
                act = ant1 + ant2;
                Console.WriteLine("-" + act);
                i++;
                ant1 = ant2;
                ant2 = act;
            } while (i <= n);
            Console.WriteLine();
        }
        static void Error () { Console.WriteLine("Opción no valida"); }
    }
}
