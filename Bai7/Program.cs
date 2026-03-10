using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai7
{
    internal class Program
    {
        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Bài 7 - Sắp xếp danh sách | SV: Lê Hoàng Hải - 2415053122213 - 225LTC#01");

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

                Console.WriteLine("Danh sách ban đầu: " + string.Join(", ", numbers));

                numbers.Sort();

                Console.WriteLine("Danh sách sau khi sắp xếp tăng dần: " + string.Join(", ", numbers));
            }
            else
            {
                Console.WriteLine("Số lượng không hợp lệ.");
            }
        }
    }
}
