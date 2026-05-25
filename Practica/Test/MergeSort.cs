using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Linq;

namespace Practica.Test
{
    public class MergeSort
    {
        public static int[] MergeArrays(int[] arr1, int[] arr2) {
            int[] result = arr1.Concat(arr2).ToArray();            
            return result.OrderBy(x => x).ToArray();
        }

        public static int[] MoveZeros(int[] arr) {
            List<int> newList = arr.ToList();
            foreach (int n in arr) {
                if (n == 0) {
                    int nn = newList[newList.IndexOf(n)];
                    newList.RemoveAt(newList.IndexOf(n));
                    newList.Insert(newList.Count, nn);
                }
            }
            foreach (int n in newList)
                Console.Write(n);

            return newList.ToArray();
        }

        public static int[] Product(int[] arr) {
            List<int> nl = arr.ToList();
            List<int> result = new List<int>();
            foreach (int n in nl) {
                int t = nl.Where(x => x != n).Aggregate((a, b) => a * b);
                result.Add(t);
            }

            return result.ToArray();
        }


        public static int[] Sum(int[] arr) {
            List<int> nl = arr.ToList();
            foreach (int n in arr) {
                int b = nl.Where(x => x != n && x + n == 9).FirstOrDefault();
                if (b != 0) {
                    return [nl.IndexOf(n), nl.IndexOf(b)];
                }
            }

            return nl.ToArray();
        }

        public static int SumEven(int[] numbers) {
            int eventNumber = 0;
            int oddNumber = 0;
            for (int i=0; i< numbers.Length; i++) {
                if (numbers[i] <= 100 && numbers[i] >= -100) {
                    if (i % 2 == 0)
                    {
                        eventNumber += numbers[i];
                    }
                    else {
                        oddNumber += numbers[i];
                    }
                }
            }

            return eventNumber - oddNumber;
        }

        public static int PairNumber(int[] n1, int[] n2) {
            int count=0;
            for (int i = 0; i < n1.Length; i++) {
                for (int j = i; j < n2.Length; j++) {
                    if (i <= j) {
                        if (n1[i] - n2[j] == n1[j] - n2[i])
                            count++;
                    }
                }
            }

            return count;
        }

        public static int[] sortBubble(int[] arr) {
            var result = arr.OrderBy(x => x).ToArray();
            foreach(int a in result)
                   Console.WriteLine(a);
            return result;
        }
    }
}
