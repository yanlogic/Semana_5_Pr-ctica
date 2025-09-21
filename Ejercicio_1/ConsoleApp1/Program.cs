using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //INICIO
            int codigo;
            double descuento, descuentoadicional = 0, precio, preciofinal, preciocondescuento;

            //PROCESO
            Console.Write("Buen día. Ingrese el precio del producto a comprar: S/"); //Se le solicita al usuario el precio del producto
            precio = double.Parse(Console.ReadLine());
            Console.WriteLine("======================="); //Separador
            Console.WriteLine("[1] - Estudiante");
            Console.WriteLine("[2] - Empleado");
            Console.WriteLine("[3] - Cliente frecuente");
            Console.WriteLine("=======================");
            Console.Write("Seleccione el código de descuento que desea usar: "); //Se solicita al usuario el código que desea usar
            codigo = int.Parse(Console.ReadLine());

            switch (codigo) //Se evalúan casos para la variable "código"
            {
                case 1:
                    descuento = 0.10;
                    break;

                case 2:
                    descuento = 0.15;
                    break;

                case 3:
                    descuento = 0.20;
                    break;

                default:
                    descuento = 0;
                    break;
            }

            if (descuento == 0) //En caso sea el descuento 0, se muestra error y termina con el programa
            {
                Console.WriteLine("Por favor, seleccione un valor válido.");
            }
            else
            {
                preciocondescuento = precio - (precio * descuento); //Se calcula lo que el cliente pagará haciendo uso de uno de los códigos de arriba
                if (precio > 500 && (codigo == 1 || codigo == 2 || codigo == 3)) //Condicional en caso el precio del producto
                                                                                 //supere los 500 soles y se verifica que la variable "código"
                                                                                 //tenga esos posibles valores
                {
                    descuentoadicional = 0.05; //Se agrega un descuento adicional del 5% si precio > 500
                }
                preciofinal = preciocondescuento - (preciocondescuento * descuentoadicional); //Precio final que se calcula restando el precio con descuento menos
                                                                                              //el producto del precio con descuento por descuento adicional
                                                                                              //En caso no se cumpla "precio > 500", al descuento adicional
                                                                                              //automáticamente se le atribuye "0" ya que se inicializó con ese valor
                                                                                              //al momento de declarar variables
                Console.WriteLine("Precio final a pagar: S/" + Math.Round(preciofinal, 2)); //Precio final a pagar redondeado a 2 decimales
            }

            //FIN
            Console.ReadKey();
        }
    }
}
