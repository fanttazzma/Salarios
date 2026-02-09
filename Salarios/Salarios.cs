using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Salarios
{
    public class Salarios
    {

        public class Datos
        {
            string nombre; int horastrabajadas; int horasextras; double sueldomensual; double pagohoras; double sueldobase; double pagoextras;
            double sueldofinal; double descuento; int bono; string categoria;
            public void PedirDatos()
            {
                Console.WriteLine("Ingrese nombre del trabajador: ");
                nombre = Console.ReadLine();
                Console.WriteLine("Horas trabajadas: ");
                horastrabajadas = int.Parse(Console.ReadLine());
                Console.WriteLine("Horas extras: ");
                horasextras = int.Parse(Console.ReadLine());
                Console.WriteLine("Sueldo mensual: ");
                sueldomensual = double.Parse(Console.ReadLine());
            }
            public void Calcular()
            {
                int hrsmes = 8 * 24;

                pagohoras = sueldomensual / hrsmes;
                sueldobase = horastrabajadas * pagohoras;
                pagoextras = horasextras * (pagohoras * 1.5);
                sueldofinal = sueldobase + horasextras;
                
                if(horastrabajadas < 160)
                {
                    descuento = sueldofinal * 0.10;

                }
                else
                {
                    descuento = 0;
                }
                 if(sueldofinal >= 12000)
                {
                    bono = 3500;
                }
                else
                {
                    bono = 0;
                }
                sueldofinal = sueldofinal - descuento + bono;
                if (sueldofinal >= 12000)
                { 
                    categoria = "A"; 
                }
                else if(sueldofinal >= 8000)
                {
                    categoria = "B";
                }
                else
                {
                    categoria = "C";
                }
            }
            public void Mostrar()
            {
                Console.WriteLine("\n===== RESULTADOS =====");
                Console.WriteLine("Nombre: " + nombre);
                Console.WriteLine("Sueldo base: $" + sueldobase);
                Console.WriteLine("Horas extras: $" + pagoextras);
                Console.WriteLine("Bono: $" + bono);
                Console.WriteLine("Descuento: $" + descuento);
                Console.WriteLine("Sueldo final: $" + sueldofinal);
                Console.WriteLine("Categoría: " + categoria);
            }

            public void Ejecutar()
            {
                PedirDatos();
                Calcular();
                Mostrar();
            }


        }



    }
}
