using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Practica.Test
{
    public class InvertVowels
    {

        public static string Invert(string word) { 
            string vowels = "aeiouAEIOU";
            char[] chars = word.ToCharArray();
           
            string s="";
            foreach (char c in chars) {
                if (vowels.Contains(c)) {
                    s += c.ToString();
                }
            }

            char[] containedVowels = s.ToCharArray();
            int vowelIndex = -1;
            for (int j = 0; j < chars.Length; j++)
            {                
                if(containedVowels.Contains(chars[j]))
                {
                    if (vowelIndex < 0)
                    {                        
                        chars[j] = containedVowels[containedVowels.Length - 1];
                        vowelIndex++;
                    }
                    else {
                        chars[j] = containedVowels[vowelIndex];
                        vowelIndex++;
                    }                    
                }
            }

            return new string(chars);
        }

        public static string Invert2(string word) {
            string vowels = "aeiou";
            List<char> existingVowels = new List<char>();
            foreach (char c in word) {
                if (vowels.Contains(c.ToString().ToLower()))
                    existingVowels.Add(c);
            }

            char lastVowel = existingVowels[existingVowels.Count - 1];
            existingVowels.RemoveAt(existingVowels.Count - 1);
            existingVowels.Insert(0, lastVowel);

            int count = 0;
            var wordArr = word.ToArray();
            for(int i=0; i< wordArr.Length;i++) {
                if (vowels.Contains(wordArr[i].ToString().ToLower())) {
                    char newVowel = existingVowels[count];
                    wordArr[i] = newVowel;
                    count++;
                }
            }

            return new string(wordArr);
        }

    }
}
