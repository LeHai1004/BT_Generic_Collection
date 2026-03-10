using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai1
{
    internal class Program
    {
        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Bài 1 - Tạo danh sách số nguyên | SV: Lê Hoàng Hải - 2415053122213 - 225LTC#01");

            List<int> numbers = new List<int>();
            numbers.Add(15);
            numbers.Add(22);
            numbers.Add(8);
            numbers.Add(45);
            numbers.Add(99);

            foreach (int n in numbers)
            {
                Console.WriteLine(n);
            }
        }
    }
}
