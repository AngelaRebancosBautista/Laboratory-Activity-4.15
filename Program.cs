using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Laboratory_Activity_15
{
    class Program
    {
        static void Main()
        {
            Console.Write("How many log lines? ");
            int n = int.Parse(Console.ReadLine());

            Dictionary<string, int> counts = new Dictionary<string, int>();

            for (int i = 0; i < n; i++)
            {
                Console.Write($"Log {i + 1}: ");
                string line = Console.ReadLine().ToUpper();

                string code = "";
                if (line.Contains("ERROR:"))
                    code = line.Substring(line.IndexOf("ERROR:") + 6).Trim();
                else if (line.Contains("WARN:"))
                    code = line.Substring(line.IndexOf("WARN:") + 5).Trim();

                if (code != "")
                {
                    if (!counts.ContainsKey(code))
                        counts[code] = 0;
                    counts[code]++;
                }
            }

            Console.Write("\nShow top how many codes? ");
            int k = int.Parse(Console.ReadLine());

            int total = counts.Values.Sum();
            var sorted = counts.OrderByDescending(x => x.Value).Take(k);

            Console.WriteLine("\nTop Codes:");
            foreach (var item in sorted)
            {
                double percent = (item.Value * 100.0) / total;
                Console.WriteLine(item.Key + " - " + item.Value + " times (" + percent.ToString("F2") + "%)");
            }
        }
    }
}
            
        
    