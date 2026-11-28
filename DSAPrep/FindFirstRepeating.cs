using System;
using System.Collections.Generic;
using System.Text;
using System;
using System.Collections.Generic;
using System.Linq;

namespace DSAPrep
{
    public class FindFirstRepeating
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
}

