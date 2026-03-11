using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai15
{
    internal class Program
    {
        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Bài 15 - Sử dụng Dictionary | SV: Lê Hoàng Hải - 2415053122213 - 225LTC#01");

            Dictionary<string, string> dictionary = new Dictionary<string, string>();
            dictionary.Add("hello", "xin chào");
            dictionary.Add("apple", "quả táo");
            dictionary.Add("computer", "máy tính");
            dictionary.Add("book", "quyển sách");
            dictionary.Add("love", "tình yêu");

            Console.Write("Nhập từ tiếng Anh cần tra: ");
            string word = Console.ReadLine().ToLower();

            if (dictionary.ContainsKey(word))
            {
                Console.WriteLine($"Nghĩa của từ '{word}' là: {dictionary[word]}");
            }
            else
            {
                Console.WriteLine($"Không tìm thấy từ '{word}' trong từ điển.");
            }
        }
    }
}
