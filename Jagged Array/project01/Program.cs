using System;

namespace project01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Jagged Array (5 طلاب)
            int[][] grades = new int[5][];

            for (int i = 0; i < 5; i++)
            {
                Console.WriteLine("Enter number of subjects for Student " + (i + 1) + ": ");
                int subjectsCount = Convert.ToInt32(Console.ReadLine());

                // إنشاء مصفوفة لكل طالب حسب عدد مواده
                grades[i] = new int[subjectsCount];

                // إدخال الدرجات
                for (int j = 0; j < subjectsCount; j++)
                {
                    Console.WriteLine("Enter grade for subject " + (j + 1) + ": ");
                    grades[i][j] = Convert.ToInt32(Console.ReadLine());
                }

                Console.WriteLine("----------------------");
            }

            // عرض النتائج
            Console.WriteLine("\nStudent Grades (Jagged Array):\n");

            for (int i = 0; i < 5; i++)
            {
                Console.WriteLine("Student " + (i + 1));

                Console.WriteLine("Number of subjects: " + grades[i].Length);

                Console.WriteLine("Grades: ");

                for (int j = 0; j < grades[i].Length; j++)
                {
                    Console.WriteLine(grades[i][j] + " ");
                }

                Console.WriteLine("\n----------------------");
            }

            Console.ReadLine();
        }
    }
}