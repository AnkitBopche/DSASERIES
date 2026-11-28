using System;
using System.Collections.Generic;
using System.Text;

namespace DSAPrep
{
    internal class Get2ndHighestRepeating
    {
        public static int GetSecondHighestRepeated(int[] nums)
        {
            Dictionary<int, int> counts = new Dictionary<int, int>();

            foreach (int num in nums)
            {
                if (counts.ContainsKey(num))
                {
                    counts[num]++;
                }
                else
                {
                    counts[num] = 1;
                }
            }

            int firstMaxFreq = 0, secondMaxFreq = 0;
            int firstMaxNum = -1, secondMaxNum = -1;
            foreach (var pair in counts)
            {
                if (pair.Value > firstMaxFreq)
                {
                    secondMaxFreq = firstMaxFreq;
                    secondMaxNum = firstMaxNum;
                    firstMaxFreq = pair.Value;
                    firstMaxNum = pair.Key;
                }
                else if (pair.Value > secondMaxFreq && pair.Value < firstMaxFreq)
                {
                    secondMaxFreq = pair.Value;
                    secondMaxNum = pair.Key;
                }

                Console.WriteLine($"Element: {pair.Key}, Count: {pair.Value}");
            }

            return secondMaxNum;
        }

        public static void Main(string[] args)
        {
            int[] nums = { 1, 2, 2, 3, 3, 3, 4, 4, 4, 4 };
            try
            {
                int secondHighestRepeated = GetSecondHighestRepeated(nums);
                Console.WriteLine($"The second highest repeated element is: {secondHighestRepeated}");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}
