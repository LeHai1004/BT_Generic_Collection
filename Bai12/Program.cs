using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai12
{
    internal class Program
    {
        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Bài 12 - Tìm sinh viên theo tên | SV: Lê Hoàng Hải - 2415053122213 - 225LTC#01");

            List<Student> students = new List<Student>
        {
            new Student { Id = 1, Name = "Nguyễn Văn A" },
            new Student { Id = 2, Name = "Trần Thị B" },
            new Student { Id = 3, Name = "Lê Hoàng Hải" },
            new Student { Id = 4, Name = "Phạm Văn C" }
        };

            Console.Write("Nhập tên sinh viên cần tìm: ");
            string searchName = Console.ReadLine();

            bool found = false;
            foreach (Student s in students)
            {
                if (s.Name.ToLower().Contains(searchName.ToLower()))
                {
                    Console.WriteLine($"Tìm thấy: ID = {s.Id}, Tên = {s.Name}");
                    found = true;
                }
            }

            if (!found)
            {
                Console.WriteLine("Không tìm thấy sinh viên nào phù hợp với từ khóa: " + searchName);
            }
        }
    }
}