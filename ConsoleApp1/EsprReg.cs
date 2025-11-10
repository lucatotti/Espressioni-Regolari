using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class EsprReg
    {
        public string espressione;
        public EsprReg(string espr) 
        {
            espressione = espr;
        }
        public void SetEspr(string espr) 
        {
            espressione = espr;
        }
        public void Controllo(string input)
        {
            bool isMatch = Regex.IsMatch(@input, espressione);
            if (isMatch)
                Console.WriteLine("match");
            else
                Console.WriteLine("mismatch");
        }
    }
}
