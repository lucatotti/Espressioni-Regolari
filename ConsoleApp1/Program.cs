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
            Console.WriteLine("Inserisci l'espressione regolare");
            string espr = Console.ReadLine();
            EsprReg Cerca = new EsprReg(espr);
            Console.WriteLine("Inserisci la stringa da comparare");
            string input = Console.ReadLine();
            Cerca.Controllo(input);
            Console.ReadKey();
        }
    }
}
