using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai13
{
    internal class Program
    {
        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Bài 13 - Đếm số sinh viên | SV: Lê Hoàng Hải - 2415053122213 - 225LTC#01");

            List<Student> students = new List<Student>
        {
            new Student { Id = 1, Name = "Nguyễn Văn A" },
            new Student { Id = 2, Name = "Trần Thị B" },
            new Student { Id = 3, Name = "Lê Hoàng Hải" },
            new Student { Id = 4, Name = "Phạm Văn C" }
        };

            Console.WriteLine("Danh sách sinh viên:");
            foreach (Student s in students)
            {
                Console.WriteLine($"ID: {s.Id} - Tên: {s.Name}");
            }

            int totalStudents = students.Count;

            Console.WriteLine("\nTổng số sinh viên trong danh sách là: " + totalStudents);
        }
    }
}
