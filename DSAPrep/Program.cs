//using DSAPrep;
//using Microsoft.VisualBasic;
//using System;

//public class Solution
//{

//    //public static int GetSecondHighestRepeated(int[] nums)
//    //{
//    //    Dictionary<int, int> counts = new Dictionary<int, int>();

//    //    foreach (int num in nums)
//    //    {
//    //        if (counts.ContainsKey(num))
//    //        {
//    //            counts[num]++;
//    //        }
//    //        else
//    //        {
//    //            counts[num] = 1;
//    //        }
//    //    }

//    //    int firstMaxFreq = 0, secondMaxFreq = 0;
//    //    int firstMaxNum = -1, secondMaxNum = -1;
//    //    foreach (var pair in counts)
//    //    {
//    //        if (pair.Value > firstMaxFreq)
//    //        {
//    //            secondMaxFreq = firstMaxFreq;
//    //            secondMaxNum = firstMaxNum;
//    //            firstMaxFreq = pair.Value;
//    //            firstMaxNum = pair.Key;
//    //        }
//    //        else if (pair.Value > secondMaxFreq && pair.Value < firstMaxFreq)
//    //        {
//    //            secondMaxFreq = pair.Value;
//    //            secondMaxNum = pair.Key;
//    //        }

//    //        Console.WriteLine($"Element: {pair.Key}, Count: {pair.Value}");
//    //    }

//    //    //var sortedCounts = counts.OrderByDescending(kvp => kvp.Value).Select(kvp => kvp.Key).ToList();

//    //    //if (sortedCounts.Count < 2)
//    //    //{
//    //    //    throw new ArgumentException("Not enough unique elements with repetitions.");
//    //    //}

//    //    // Implementation for finding the second highest repeated element
//    //    return secondMaxNum;
//    //}


//    //public int[] TwoSum(int[][] grid) { 

//    //    int n = grid.Length;
//    //    int totalElements = n * n;
//    //    int[] counts = new int[totalElements+1];

//    //    foreach (var row in grid)
//    //    {
//    //        foreach (int num in row)
//    //        {
//    //            counts[num]++;
//    //        }
//    //    }

//    //    for (int i = 1; i <= totalElements; i++)
//    //    { 

//    //    }

//    //    return new int[] { 0, 0 };
//    //}
//    //public static void Main(string[] args)
//    //{
//    //    Solution solution = new Solution();
//    //    int[][] grid = new int[][]
//    //    {
//    //        new int[] { 1, 2, 3 },
//    //        new int[] { 4, 5, 6 },
//    //        new int[] { 7, 8, 9 }
//    //    };
//    //    int[] result = solution.TwoSum(grid);
//    //    Console.WriteLine("Hello World!");
//    //}

//    //public static void Main(string[] args)
//    //{
//    //    int[] nums = { 1, 2, 2, 3, 3, 3, 4, 4, 4, 4 };
//    //    try
//    //    {
//    //        int secondHighestRepeated = GetSecondHighestRepeated(nums);
//    //        Console.WriteLine($"The second highest repeated element is: {secondHighestRepeated}");
//    //    }
//    //    catch (ArgumentException ex)
//    //    {
//    //        Console.WriteLine(ex.Message);
//    //    }
//    //}


//    //// program to find the repeated and missing number in an array
//    ///
//    public int[] FindDuplicateandRepeating(int[][] nums)
//    {
//        int[] result = new int[2];

//        Dictionary<int, int> keyValuePairs = new Dictionary<int, int>();
//        int actualsum = 0;
//        int duplicateNumber = -1;
//        for (int i = 0; i < nums.Length; i++)
//        {
//            for (int j = 0; j < nums[i].Length; j++)
//            {
//                actualsum += nums[i][j];
//                if (keyValuePairs.ContainsKey(nums[i][j]))
//                {
//                    duplicateNumber = nums[i][j];
//                }
//                else
//                {
//                    keyValuePairs.TryAdd(nums[i][j], 1);
//                }
//            }
//        }

//        int expectedSum = (nums.Length * nums.Length * (nums.Length*nums.Length + 1)) / 2;
//        int repeatedNumber = expectedSum + duplicateNumber - actualsum;

//        result[0] = duplicateNumber;
//        result[1] = repeatedNumber;
//        return result;
//    }

//    public static void Main(string[] args)
//    {
//        Solution solution = new Solution();

//        int[][] grid = new int[][]
//        {
//            new int[] {9,1,7},
//            new int[] {8,9,2},
//            new int[] {3,4,6}
//        };

//        int[] result = solution.FindDuplicateandRepeating(grid);
//    }
//}

// Online C# compiler (editor) for free
// Write and run C# online using this editor.

using System;
using System.Collections.Generic;
using System.Linq;
public class Program
{
    public static void Main()
    {
        var transactions = new[] { "tran1", "tran1", "tran2", "tran3", "tran3" };
        var frequency = Findconcurrentkeyvalue(transactions);

        foreach (var kvp in frequency)
        {
            Console.WriteLine($"Transaction: {kvp.Key}, Frequency: {kvp.Value}");
        }

        var sortedFrequency = frequency.OrderByDescending(kvp => kvp.Value).ToList();

        var result = sortedFrequency.Where(kvp => kvp.Value == 1).Select(kvp => kvp.Key).ToList();
        
            Console.WriteLine("First transaction with frequency 1: {0}", result.FirstOrDefault());
    }

    public static Dictionary<string, int> Findconcurrentkeyvalue(IEnumerable<string> items)
    {
        var counts = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

        foreach (var item in items)
        {
            if (counts.ContainsKey(item))
            {
                counts[item]++;
            }
            else
            {
                counts[item] = 1;
            }
        }

        return counts;
    }
}