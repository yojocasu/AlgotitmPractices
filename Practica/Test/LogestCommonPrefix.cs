using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practica.Test
{
    public class LogestCommonPrefix
    {
        public static string LongestCommonPrefix(string[] words) {
            string longestWord = string.Empty;
            foreach (string word in words)
            {
                if (string.IsNullOrEmpty(longestWord))
                {
                    longestWord = word;
                }
                else {
                    if (word.Length < longestWord.Length) {
                        longestWord = word;
                    }
                }
            }

            string pre = string.Empty;
            string temp = string.Empty;
            foreach (char c in longestWord) {
                temp += c;
                int count = 0;
                foreach (string w in words) {
                    if (w.StartsWith(temp)) {
                        count++;
                    }
                }
                if (count == words.Length)
                {
                    pre = temp;
                }
                else {
                    break;
                }
            }

            return pre;
        }

        public static string LongestCommonPrefix2(string[] words) {
            List<string> newWords = words.OrderBy(x => x.Length).ToList();
            string prefix = newWords.FirstOrDefault() ?? "";
            int newWordsCount = newWords.Count;

            string pre = string.Empty;
            foreach (char c in prefix) {
                int count = newWords.Where(x => x.StartsWith(pre + c)).Count();
                if (count < newWordsCount) {
                    break;
                }
                pre += c;
            }

            return pre;
        }

    }
}
