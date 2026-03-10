using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai4
{
    internal class Program
    {
        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Bài 4 - Đếm số chẵn | SV: Lê Hoàng Hải - 2415053122213 - 225LTC#01");

            List<int> numbers = new List<int> { 15, 22, 8, 45, 90, 11, 24, 7 };

            Console.WriteLine("Danh sách các số: " + string.Join(", ", numbers));

            int count = 0;
            foreach (int num in numbers)
            {
                if (num % 2 == 0)
                {
                    count++;
                }
            }

            Console.WriteLine("Số lượng số chẵn trong danh sách là: " + count);
        }
    }
}
