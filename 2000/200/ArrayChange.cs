using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DailyExercises
{
    /// <summary>
    /// 2295. 替换数组中的元素
    /// </summary>
    internal class ArrayChange
    {
        public static int[] Run(int[] nums, int[][] operations)
        {
            Dictionary<int, int> map = new Dictionary<int, int>();
            for (int i = 0; i < nums.Length; i++) 
            {
                map[nums[i]] = i;
            }

            for (int i = 0; i < operations.Length; i++) 
            {
                var change = operations[i];
                int index = map[change[0]];
                map[change[0]] = -1;
                map[change[1]] = index;
                nums[index] = change[1];
            }

            return nums;
        }
    }
}
