using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai3
{
    internal class Program
    {
        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Bài 3 - Tìm số lớn nhất | SV: Lê Hoàng Hải - 2415053122213 - 225LTC#01");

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

                int max = numbers[0];
                foreach (int num in numbers)
                {
                    if (num > max)
                    {
                        max = num;
                    }
                }

                Console.WriteLine("Số lớn nhất trong danh sách là: " + max);
            }
            else
            {
                Console.WriteLine("Danh sách trống hoặc số lượng không hợp lệ.");
            }
        }
    }
}
