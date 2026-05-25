using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;

namespace Practica.Test
{
    public class NoRepeated
    {
        public static string NoRepeatedString(string text) {

            Dictionary<string, int> conteo = new Dictionary<string, int>();

            Array Existe = new Array[text.Length];
            char[] c = text.ToCharArray();

            foreach (char ch in text) {
                if (!conteo.ContainsKey(ch.ToString()))
                {
                    conteo[ch.ToString()] = 0;
                }
                conteo[ch.ToString()] +=  1;
                
            }

            string final = string.Empty;
            foreach (var kvp in conteo)
            {
                if( kvp.Value ==1)
                {
                    final = kvp.Key;
                    break;
                }
            }

            return final;
        }

        public static string NoRepeatedString2(string text)
        {
            Dictionary<char, int> conteo = new Dictionary<char, int>();
            List<char> list = text.ToList();

            foreach (char a in text)
            {
                if (!conteo.ContainsKey(a))
                {
                    int count = list.Where(x => x.Equals(a)).Count();
                    conteo[a] = count;
                }
            }

            foreach (char a in text)
            {
                if (conteo[a] == 1)
                    return a.ToString();
            }

            return string.Empty;
        }
    }
}
