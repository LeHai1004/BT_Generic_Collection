using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai17
{
    internal class Program
    {
        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Bài 17 - Tìm phần tử xuất hiện nhiều nhất | SV: Lê Hoàng Hải - 2415053122213 - 225LTC#01");

            List<int> numbers = new List<int>();

            Console.Write("Nhập số lượng phần tử: ");
            if (int.TryParse(Console.ReadLine(), out int n) && n > 0)
            {
                for (int i = 0; i < n; i++)
                {
                    Console.Write($"Nhập phần tử thứ {i + 1}: ");
                    if (int.TryParse(Console.ReadLine(), out int val))
                    {
                        numbers.Add(val);
                    }
                }

                Dictionary<int, int> counts = new Dictionary<int, int>();
                foreach (int num in numbers)
                {
                    if (counts.ContainsKey(num))
                    {
                        counts[num]++;
                    }
                    else
                    {
                        counts.Add(num, 1);
                    }
                }

                int mostFrequent = numbers[0];
                int maxCount = 0;

                foreach (KeyValuePair<int, int> pair in counts)
                {
                    if (pair.Value > maxCount)
                    {
                        maxCount = pair.Value;
                        mostFrequent = pair.Key;
                    }
                }

                Console.WriteLine($"\nSố xuất hiện nhiều nhất là: {mostFrequent} (với {maxCount} lần xuất hiện)");
            }
            else
            {
                Console.WriteLine("Số lượng không hợp lệ.");
            }
        }
    }
}
