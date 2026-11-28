using System;
using System.Collections.Generic;
using System.Text;

namespace DSAPrep
{
    public class findDuplicateandRepeatedNumber()
    {
        public int[] FindDuplicateandRepeating(int[][] nums)
        {
            int[] result = new int[2];

            Dictionary<int, int> keyValuePairs = new Dictionary<int, int>();
            int actualsum = 0;
            int duplicateNumber = -1;
            for (int i = 0; i < nums.Length; i++)
            {
                for (int j = 0; j < nums[i].Length; j++)
                {
                     actualsum += nums[i][j];
                    if (keyValuePairs.ContainsKey(nums[i][j]))
                    { 
                     duplicateNumber = nums[i][j];
                    }
                    else
                    {
                        keyValuePairs.TryAdd(nums[i][j], 1);
                    }

                   int expectedSum = (nums.Length * (nums.Length + 1)) / 2;
                    int repeatedNumber = expectedSum+duplicateNumber - actualsum;


                    result[0] = duplicateNumber;
                    result[1] = repeatedNumber;


                }
            }

            return result;
        }

    public static void main(string[] args)
        {
            findDuplicateandRepeatedNumber solution = new findDuplicateandRepeatedNumber();

           int[][] grid = new int[][]
           {
            new int[] {9,1,7},
            new int[] {8,9,2},
            new int[] {3,4,6}
           };

            int[] result = solution.FindDuplicateandRepeating(grid);
        }
    }
}
