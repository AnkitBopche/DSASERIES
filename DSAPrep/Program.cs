//using DSAPrep;
//using Microsoft.VisualBasic;
//using System;

//public class Solution
//{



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


// program to find the repeated and missing number in an array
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
        }
    }

    int expectedSum = (nums.Length * nums.Length * (nums.Length * nums.Length + 1)) / 2;
    int repeatedNumber = expectedSum + duplicateNumber - actualsum;

    result[0] = duplicateNumber;
    result[1] = repeatedNumber;
    return result;
}

public static void Main(string[] args)
{
    Solution solution = new Solution();

    int[][] grid = new int[][]
    {
            new int[] {9,1,7},
            new int[] {8,9,2},
            new int[] {3,4,6}
    };

    int[] result = solution.FindDuplicateandRepeating(grid);
}
