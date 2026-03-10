using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai14
{
    internal class Program
    {
        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Bài 14 - Xóa sinh viên theo ID | SV: Lê Hoàng Hải - 2415053122213 - 225LTC#01");

            List<Student> students = new List<Student>
        {
            new Student { Id = 1, Name = "Nguyễn Văn A" },
            new Student { Id = 2, Name = "Trần Thị B" },
            new Student { Id = 3, Name = "Lê Hoàng Hải" },
            new Student { Id = 4, Name = "Phạm Văn C" }
        };

            Console.WriteLine("Danh sách sinh viên ban đầu:");
            foreach (Student s in students)
            {
                Console.WriteLine($"ID: {s.Id} - Tên: {s.Name}");
            }

            Console.Write("\nNhập ID sinh viên cần xóa: ");
            if (int.TryParse(Console.ReadLine(), out int idToRemove))
            {
                Student studentToRemove = null;
                foreach (Student s in students)
                {
                    if (s.Id == idToRemove)
                    {
                        studentToRemove = s;
                        break;
                    }
                }

                if (studentToRemove != null)
                {
                    students.Remove(studentToRemove);
                    Console.WriteLine("Đã xóa thành công sinh viên có ID " + idToRemove);
                }
                else
                {
                    Console.WriteLine("Không tìm thấy sinh viên có ID " + idToRemove);
                }
            }
            else
            {
                Console.WriteLine("ID không hợp lệ.");
            }

            Console.WriteLine("\nDanh sách sinh viên hiện tại:");
            foreach (Student s in students)
            {
                Console.WriteLine($"ID: {s.Id} - Tên: {s.Name}");
            }
        }
    }
}
