using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai9
{
    internal class Program
    {
        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Bài 9 - Loại bỏ phần tử trùng lặp | SV: Lê Hoàng Hải - 2415053122213 - 225LTC#01");

            List<int> originalList = new List<int>();

            Console.Write("Nhập số lượng phần tử: ");
            if (int.TryParse(Console.ReadLine(), out int n) && n > 0)
            {
                for (int i = 0; i < n; i++)
                {
                    Console.Write($"Nhập phần tử thứ {i + 1}: ");
                    if (int.TryParse(Console.ReadLine(), out int val))
                    {
                        originalList.Add(val);
                    }
                }

                Console.WriteLine("Danh sách ban đầu: " + string.Join(", ", originalList));

                List<int> uniqueList = new List<int>();
                foreach (int item in originalList)
                {
                    if (!uniqueList.Contains(item))
                    {
                        uniqueList.Add(item);
                    }
                }

                Console.WriteLine("Danh sách sau khi loại bỏ trùng lặp: " + string.Join(", ", uniqueList));
            }
            else
            {
                Console.WriteLine("Số lượng không hợp lệ.");
            }
        }
    }
}
