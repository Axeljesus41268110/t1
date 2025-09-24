using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace T1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string FACULTAD, CARRERA, COLE;
            double COSTO_CICLO, MONTOPORCREDITOINDI, POR_CICLO, PORDESC, PORINCR, MENS, TOTAL, INCREMENTO, DESCUENTO, MONTOPAGAR, MONTOPAGARCRED;
            int CREDITOS, TOTAL_CREDITOS, PROM, NOTAS;
            COSTO_CICLO = 0;
            POR_CICLO = 0;
            TOTAL = 0;

            Console.WriteLine("Seleccione una facultad: ");
            Console.Write("1.MEDICINA\n, 2.INGIENERIA\n, 3. NEGOCIOS\n, 4. EDUCACION\n  ");
            FACULTAD = Console.ReadLine();
            Console.WriteLine("Ingrese cantidad de creditos 1-26: ");
            CREDITOS = int.Parse(Console.ReadLine());
            Console.WriteLine("Ingrese promedio de notas: ");
            PROM = int.Parse(Console.ReadLine());
            Console.WriteLine("Colegio proviene nacional/privado: ");
            COLE = Console.ReadLine();

            switch (CARRERA)
            {
                case "MEDICINA":
            }

            if (CREDITOS >= 1 && CREDITOS <= 12)
                PORDESC = 0.75;
            else if (CREDITOS >= 13 && CREDITOS <= 22)
                PORDESC = 1.00;
            else if (CREDITOS >= 23 && CREDITOS <= 26)
                PORDESC = 1.15;
            else
            {
                Console.WriteLine("Numero de creditos invalido");
                return;
                MONTOPAGARCRED = COSTO_CICLO * PORDESC;
                MONTOPORCREDITOINDI = MONTOPAGARCRED / CREDITOS;

                if (PROM >= 16)
                    PORDESC = 0.10 * COSTO_CICLO;
                TOTAL = MONTOPAGARCRED - PORDESC - DESCUENTO;
               
            }










        }
    }
}
