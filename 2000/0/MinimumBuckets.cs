using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DailyExercises
{
    /// <summary>
    /// 2086. 喂食仓鼠的最小食物桶数
    /// </summary>
    internal class MinimumBuckets
    {
        public static int Run(string hamsters)
        {
            Dictionary<int, List<int>> restaurantCustomers = [];
            for (int i = 0; i < hamsters.Length; i++)
            {
                var now = hamsters[i];
                if (now == 'H')
                {
                    bool hasFood4Left = i != 0 && hamsters[i - 1] != 'H';
                    bool hasFood4Right = i != hamsters.Length - 1 && hamsters[i + 1] != 'H';
                    if(!hasFood4Left && !hasFood4Right)
                    {
                        return -1;
                    }

                    if (hasFood4Left)
                    {
                        if(restaurantCustomers.ContainsKey(i - 1))
                        {
                            restaurantCustomers[i - 1].Add(i);
                        }
                        else
                        {
                            restaurantCustomers[i - 1] = [i];
                        }                    
                    }
                    if (hasFood4Right)
                    {
                        if(restaurantCustomers.ContainsKey(i + 1))
                        {
                            restaurantCustomers[i + 1].Add(i);
                        }
                        else
                        {
                            restaurantCustomers[i + 1] = [i];
                        }
                    }
                }
            }

            Dictionary<int, int> hamsterRestaurant = new Dictionary<int, int>();

            foreach(var item in restaurantCustomers)
            {
                var customers = item.Value;
                foreach (var customer in customers) 
                {
                    if(hamsterRestaurant.TryGetValue(customer, out int competitor))
                    {
                        var strength = hamsterRestaurant.Values.Count(v => v == competitor);
                        if(strength < 2)
                            hamsterRestaurant[customer] = item.Key;
                    }
                    else
                    {
                        hamsterRestaurant[customer] = item.Key;
                    }
                }
            }

            return hamsterRestaurant.Values.Distinct().Count();
        }

        public static int Run2(string hamsters)
        {
            Dictionary<int, int> hamsterRestaurant = new Dictionary<int, int>();

            for (int i = 0; i < hamsters.Length; i++)
            {
                var now = hamsters[i];
                if (now == 'H')
                {
                    bool hasFood4Left = i != 0 && hamsters[i - 1] != 'H';
                    bool hasFood4Right = i != hamsters.Length - 1 && hamsters[i + 1] != 'H';
                    if (!hasFood4Left && !hasFood4Right)
                    {
                        return -1;
                    }
                }
                else
                {
                    List<int> customers = new List<int>();
                    if(i != 0 && hamsters[i - 1] == 'H')
                    {
                        customers.Add(i - 1);
                    }

                    if(i != hamsters.Length - 1 && hamsters[i + 1] == 'H')
                    {
                        customers.Add(i + 1);
                    }

                    foreach (var customer in customers)
                    {
                        if (hamsterRestaurant.TryGetValue(customer, out int competitor))
                        {
                            var strength = hamsterRestaurant.Values.Count(v => v == competitor);
                            if (strength < 2)
                                hamsterRestaurant[customer] = i;
                        }
                        else
                        {
                            hamsterRestaurant[customer] = i;
                        }
                    }
                }
            }

            return hamsterRestaurant.Values.Distinct().Count();
        }

        public static int Run3(string hamsters)
        {
            List<char> hamsterList = [.. hamsters];
            for (int i = 0; i < hamsterList.Count; i++)
            {
                var now = hamsters[i];
                if (now == 'H')
                {
                    bool hasFood4Left = i != 0 && hamsterList[i - 1] != 'H';
                    bool hasFood4Right = i != hamsterList.Count - 1 && hamsterList[i + 1] != 'H';
                    if (!hasFood4Left && !hasFood4Right)
                    {
                        return -1;
                    }

                    if (hasFood4Left)
                    {
                        if (hamsterList[i - 1] == 'F')
                            continue;

                        if(!hasFood4Right)
                            hamsterList[i - 1] = 'F';
                    }

                    if(hasFood4Right)
                    {
                        hamsterList[i + 1] = 'F';
                    }
                }
               
            }

            return hamsterList.Count(v => v == 'F');
        }
    }
}
