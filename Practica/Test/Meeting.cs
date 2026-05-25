using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Linq;
namespace Practica.Test
{
    public class Meeting
    {
        public static int EarliestMeeting(int[][] employee1, int[][] employee2) {

            int[] orderArray(IEnumerable<int> allNumbers) => allNumbers.OrderBy(x => x).ToArray();

            int[] getArray(int[][] ar) {
                List<int> result = new List<int>();
                for (int i = 0; i < ar.Length; i++) {
                    result.Add(ar[i][0]);
                    result.Add(ar[i][1]);
                }
                return result.ToArray();
            }
            int[] emp1 = getArray(employee1);
            int[] emp2 = getArray(employee2);

            int[] result = orderArray(emp1.Concat(emp2).ToArray());

            int pre = result[0];

            for (int i = 1; i < result.Length; i++) {
                if (result[i] - pre != 120)
                {
                    pre = result[i];
                }
                else {
                    //.pre = result[i];
                    break;
                }
            }
            return pre;
        }

        public static int EarliestMeeting2(int[][] employee1, int[][] employee2) {
            List<int> l1 = employee1.SelectMany(x => x).ToList();
            List<int> l2 = employee2.SelectMany(x => x).ToList();

            List<int> result = l1.Concat(l2).OrderBy(x => x).ToList();

            int pre = result[0];
            foreach(int e in result)
            {
                if (e - pre == 120)
                {
                    break; 
                }
                pre = e;
            }

            return pre;

        }



    }
}
