using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai16
{
    internal class Program
    {
        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Bài 16 - Đếm số lần xuất hiện | SV: Lê Hoàng Hải - 2415053122213 - 225LTC#01");

            Console.Write("Nhập một chuỗi: ");
            string input = Console.ReadLine();

            Dictionary<char, int> charCount = new Dictionary<char, int>();

            foreach (char c in input)
            {
                if (charCount.ContainsKey(c))
                {
                    charCount[c]++;
                }
                else
                {
                    charCount.Add(c, 1);
                }
            }

            Console.WriteLine("Kết quả:");
            foreach (KeyValuePair<char, int> item in charCount)
            {
                Console.WriteLine($"{item.Key} : {item.Value}");
            }
        }
    }
}
