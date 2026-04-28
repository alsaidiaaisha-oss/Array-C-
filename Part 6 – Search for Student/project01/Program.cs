using System;

namespace project01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Part 1: Student Names
            string[] studentNames = new string[5];

            Console.WriteLine("Enter student names:");

            for (int i = 0; i < studentNames.Length; i++)
            {
                Console.WriteLine("Student " + (i + 1) + ": ");
                studentNames[i] = Console.ReadLine();
            }

            Console.WriteLine("\n--------------------------");

            // Part 2: Student Grades
            int[,] grades = new int[5, 3];
            string[] subjects = { "Math", "Science", "English" };

            for (int i = 0; i < 5; i++)
            {
                Console.WriteLine("\nEnter grades for " + studentNames[i]);

                for (int j = 0; j < 3; j++)
                {
                    Console.WriteLine("Enter " + subjects[j] + ": ");
                    grades[i, j] = Convert.ToInt32(Console.ReadLine());
                }
            }

            Console.WriteLine("\n--------------------------");

            // Part 3 + 4: Table + Average
            Console.WriteLine("Student Grades Table:\n");

            Console.WriteLine("{0,-12}", "Student");

            for (int j = 0; j < 3; j++)
            {
                Console.WriteLine("{0,-12}", subjects[j]);
            }

            Console.Write("{0,-12}", "Average");

            Console.WriteLine();
            Console.WriteLine("--------------------------------------------------");

            for (int i = 0; i < 5; i++)
            {
                Console.WriteLine("{0,-12}", studentNames[i]);

                int sum = 0;

                for (int j = 0; j < 3; j++)
                {
                    Console.WriteLine("{0,-12}", grades[i, j]);
                    sum += grades[i, j];
                }

                double avg = sum / 3.0;
                Console.WriteLine("{0,-12:F2}", avg); // تحسين: رقمين بعد الفاصلة

                Console.WriteLine();
            }

            Console.WriteLine("\n--------------------------");

            // Part 7: Highest Grade
            int highest = grades[0, 0];

            for (int i = 0; i < 5; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    if (grades[i, j] > highest)
                    {
                        highest = grades[i, j];
                    }
                }
            }

            Console.WriteLine("\nHighest Grade in the system: " + highest);

            // Part 6: Search Student
            Console.WriteLine("\nEnter student name to search: ");
            string searchName = Console.ReadLine();

            int index = Array.IndexOf(studentNames, searchName);

            if (index != -1)
            {
                Console.WriteLine("Student found at index: " + index);
            }
            else
            {
                Console.WriteLine("Student not found");
            }

            Console.ReadLine();
        }
    }
}