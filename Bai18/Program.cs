using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai18
{
    internal class Program
    {
        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Bài 18 - Quản lý điểm sinh viên | SV: Lê Hoàng Hải - 2415053122213 - 225LTC#01");

            List<Student> students = new List<Student>
        {
            new Student { Name = "Nguyễn Văn A", Score = 7.5 },
            new Student { Name = "Trần Thị B", Score = 9.0 },
            new Student { Name = "Lê Hoàng Hải", Score = 8.5 },
            new Student { Name = "Phạm Văn C", Score = 9.0 }
        };

            Console.WriteLine("Danh sách sinh viên:");
            foreach (Student s in students)
            {
                Console.WriteLine($"- Tên: {s.Name}, Điểm: {s.Score}");
            }

            double maxScore = students[0].Score;
            foreach (Student s in students)
            {
                if (s.Score > maxScore)
                {
                    maxScore = s.Score;
                }
            }

            Console.WriteLine("\nSinh viên có điểm cao nhất:");
            foreach (Student s in students)
            {
                if (s.Score == maxScore)
                {
                    Console.WriteLine($"- Tên: {s.Name}, Điểm: {s.Score}");
                }
            }
        }
    }
}
