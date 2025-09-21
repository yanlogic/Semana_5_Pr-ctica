using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Inicio
            int nota; //Se declara la variable nota

            //Proceso
            Console.Write("Buen día. Ingrese una nota: "); //Se le solicita al usuario la nota
            nota = int.Parse(Console.ReadLine());

            if (nota >= 0 && nota <= 20)
            {
                Console.WriteLine("================="); //Separador
                switch (nota) //Se evalúa el rendimiento dependiendo de la nota
                {
                    case int _ when (nota >= 0 && nota <= 10):
                        Console.WriteLine("Rendimiento: Desaprobado.");
                        break;

                    case int _ when (nota >= 11 && nota <= 13):
                        Console.WriteLine("Rendimiento: Regular.");
                        break;

                    case int _ when (nota >= 14 && nota <= 17):
                        Console.WriteLine("Rendimiento: Bueno.");
                        break;

                    default:
                        Console.WriteLine("Rendimiento: Excelente.");
                        break;
                }

                if (nota >= 14 && nota % 2 == 0) //Condicional para cualquier número mayor a 14 y par
                {
                    Console.WriteLine("Buen rendimiento con nota par.");
                }
                else
                {
                    if (nota >= 14 && nota % 2 != 0) //Condicional para cualquier número mayor a 14 e impar
                    {
                        Console.WriteLine("Buen rendimiento con nota impar.");
                    }
                    else
                    {
                        if ((nota % 2 != 0 || nota < 11) || nota == 12) //Condicional para cualquier número menor a 11 e impar 
                                                                        //También se evalúa 12 como caso especial
                        {
                            Console.WriteLine("Necesita reforzar.");
                        }
                    }
                }

                Console.WriteLine("Raíz cuadrada de la nota: " + Math.Round(Math.Sqrt(nota), 1)); //Raíz cuadrada de la nota redondeada a 1 decimal
                Console.WriteLine("Potencia al cubo de la nota: " + Math.Pow(nota, 3)); //Potencia cúbica de la nota
            }
            else
            {
                Console.WriteLine("Error. Ingrese una nota válida."); //Lo que se muestra en pantalla en caso la nota no cumpla con el rango 0 - 20
            }

            //Fin
            Console.ReadKey();
        }
    }
}
