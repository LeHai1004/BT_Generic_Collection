using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai11
{
    internal class Program
    {
        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Bài 11 - Lưu danh sách sinh viên | SV: Lê Hoàng Hải - 2415053122213 - 225LTC#01");

            List<Student> students = new List<Student>();

            Student s1 = new Student();
            s1.Id = 1;
            s1.Name = "Nguyễn Văn A";
            students.Add(s1);

            Student s2 = new Student();
            s2.Id = 2;
            s2.Name = "Trần Thị B";
            students.Add(s2);

            Student s3 = new Student();
            s3.Id = 3;
            s3.Name = "Lê Hoàng Hải";
            students.Add(s3);

            Console.WriteLine("\nDanh sách sinh viên:");
            foreach (Student s in students)
            {
                Console.WriteLine($"ID: {s.Id} - Tên: {s.Name}");
            }
        }
    }
}
