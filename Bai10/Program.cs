using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai10
{
    internal class Program
    {
        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Bài 10 - Tìm phần tử nhỏ nhất | SV: Lê Hoàng Hải - 2415053122213 - 225LTC#01");

            List<int> numbers = new List<int> { 45, 12, 78, 5, 89, 23, 1, 56 };

            Console.WriteLine("Danh sách các số: " + string.Join(", ", numbers));

            if (numbers.Count > 0)
            {
                int min = numbers[0];
                foreach (int num in numbers)
                {
                    if (num < min)
                    {
                        min = num;
                    }
                }

                Console.WriteLine("Số nhỏ nhất trong danh sách là: " + min);
            }
            else
            {
                Console.WriteLine("Danh sách trống.");
            }
        }
    }
}
