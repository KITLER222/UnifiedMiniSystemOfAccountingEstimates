using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UnifiedMiniSystemOfAccountingEstimates
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Введите колличество сдуентов");
            int n = int.Parse(Console.ReadLine());

            string[] names = new string[n];
            int[] grades = new int[n];

            double sum = 0;
            bool fail = false;

            for (int i = 0; i < n; i++)
            {
                Console.Write($"Студент №{i + 1} - Введите имя ");
                names[i] = Console.ReadLine();

                Console.Write($"Студент №{i + 1} - Введите балл ");
                grades[i] = int.Parse(Console.ReadLine());
                sum += grades[i];

                if (grades[i] < 50)
                {
                    fail = true;
                }
            }

            double avg = sum / n;

            List<string> students = new List<string>();
            for (int i = 0; i < n; i++)
            {
                if (grades[i] >= 85)
                {
                    students.Add(names[i]);
                }
            }
            Console.WriteLine();
            Console.WriteLine($"Средний балл: {avg:F1}");
            Console.WriteLine($"Отличники: " + (students.Count > 0 ? string.Join(",", students) :"нет"));
            Console.WriteLine("Есть ли оценки ниже 50: " + (fail ? "Да" : "Нет"));
        }
    }
}
