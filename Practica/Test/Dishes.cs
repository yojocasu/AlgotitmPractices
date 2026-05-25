using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practica.Test
{
    public  class Dishes
    {

        public static List<List<string>> orderDishes(string[][] dishes) {

            var newDishes = new Dictionary<string, List<string>>();

            foreach (var d in dishes) {
                string dish = d[0];
                for (int i = 1; i < d.Length; i++) {
                    if (!newDishes.ContainsKey(d[i])) {
                        newDishes[d[i]] = new List<string>();
                    }
                    newDishes[d[i]].Add(dish);
                }
            }

            var result = new List<List<string>>();
            foreach (var d in newDishes) {
                if (d.Value.Count < 2)
                    continue;

                d.Value.Sort();

                var list = new List<string>();
                list.Add(d.Key);
                list.AddRange(d.Value);

                result.Add(list);

            }
            

            return result;

        }
    }
}
