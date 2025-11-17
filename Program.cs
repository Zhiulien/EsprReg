using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace projetto_espr_reg
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Inserisci la stringa su cui verificare il match");
            string input = Console.ReadLine();
            Console.WriteLine("Ora inserisci l'espressione regolare da utilizzare");
            string regepr = Console.ReadLine();

            RegEspr regEspr = new RegEspr();
            string res = regEspr.Result(input, regepr);
            Console.WriteLine("La stringa che hai inserito fa " + res);
            Console.ReadKey();
        }
    }
}
