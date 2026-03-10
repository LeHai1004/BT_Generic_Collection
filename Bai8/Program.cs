using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai8
{
    internal class Program
    {
        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Bài 8 - Đảo ngược danh sách | SV: Lê Hoàng Hải - 2415053122213 - 225LTC#01");

            List<int> numbers = new List<int> { 10, 20, 30, 40, 50, 60 };

            Console.WriteLine("Danh sách ban đầu: " + string.Join(", ", numbers));

            numbers.Reverse();

            Console.WriteLine("Danh sách sau khi đảo ngược: " + string.Join(", ", numbers));
        }
    }
}
