using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace projetto_espr_reg
{
    internal class RegEspr
    {
        /**
         * Metodo che restituisce se una stringa matcha con una espressione regolare
         * 
         */
        /// <summary>
        /// Metodo che restituisce se una stringa matcha con una espressione regolare 
        /// </summary>
        /// <param name="input">la stringa su cui verificare il match</param>
        /// <param name="input">l'espressione regolare da utilizzare</param>
        /// <returns>ritorna la stringa "match" o "mismatch"</returns>
        public string Result(string input, string regex)
        {
            string res;
            Match results = Regex.Match(input, regex);
            if (results.Success)
            {
                res = "match";
            }
            else
            {
                res = "mismatch";
            }
            return res;
        }
    }
}
