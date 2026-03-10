using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai5
{
    internal class Program
    {
        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Bài 5 - Xóa phần tử khỏi List | SV: Lê Hoàng Hải - 2415053122213 - 225LTC#01");

            List<string> students = new List<string> { "An", "Bình", "Chi", "Dũng", "Hải" };

            Console.WriteLine("Danh sách sinh viên ban đầu: " + string.Join(", ", students));
            Console.Write("Nhập tên sinh viên cần xóa: ");

            string nameToRemove = Console.ReadLine();

            if (students.Remove(nameToRemove))
            {
                Console.WriteLine("Đã xóa thành công sinh viên " + nameToRemove);
            }
            else
            {
                Console.WriteLine("Không tìm thấy sinh viên " + nameToRemove + " trong danh sách.");
            }

            Console.WriteLine("Danh sách sau khi xóa: " + string.Join(", ", students));
        }
    }
}
