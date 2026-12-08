using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DailyExercises
{
    /// <summary>
    /// 2256. 最小平均差
    /// </summary>
    internal class MinimumAverageDifference
    {
        public static int Run(int[] nums)
        {
            long[] sum = new long[nums.Length];
            sum[0] = nums[0];
            for (int i = 1; i < nums.Length; i++)
            {
                sum[i] = sum[i - 1] + nums[i];
            }

            long min = long.MaxValue;
            int index = -1;

            for (int i = 0; i < nums.Length; i++)
            {
                long left = sum[i] / (i + 1);
                long right;
                if (i < nums.Length - 1) 
                {
                    right = (sum[^1] - sum[i]) / (nums.Length - i - 1);
                }
                else
                {
                    right = 0;
                }

                long diff = Math.Abs(left - right);
                if(diff < min)
                {
                    min = diff;
                    index = i;
                }
            }

            return index;
        }
    }
}
