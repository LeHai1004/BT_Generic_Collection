using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai6
{
    internal class Program
    {
        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Bài 6 - Kiểm tra phần tử tồn tại | SV: Lê Hoàng Hải - 2415053122213 - 225LTC#01");

            List<string> items = new List<string> { "Laptop", "Chuột", "Bàn phím", "Màn hình", "Tai nghe" };

            Console.WriteLine("Danh sách thiết bị: " + string.Join(", ", items));
            Console.Write("Nhập tên thiết bị cần kiểm tra: ");

            string searchItem = Console.ReadLine();

            if (items.Contains(searchItem))
            {
                Console.WriteLine("Thiết bị '" + searchItem + "' có tồn tại trong danh sách.");
            }
            else
            {
                Console.WriteLine("Thiết bị '" + searchItem + "' không tồn tại trong danh sách.");
            }
        }
    }
}
