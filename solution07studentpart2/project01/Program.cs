using System;

namespace project01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[,] grades = new int[5, 3];
            string[] subjects = { "Math", "Science", "English" };

            // إدخال الدرجات
            for (int i = 0; i < 5; i++)
            {
                Console.WriteLine("Enter grades for student " + (i + 1));

                for (int j = 0; j < 3; j++)
                {
                    Console.Write("Enter " + subjects[j] + ": ");
                    grades[i, j] = Convert.ToInt32(Console.ReadLine());
                }

                Console.WriteLine("------------------------");
            }

            // عرض الدرجات
            /* Console.WriteLine("\nStudent Grades:");

             for (int i = 0; i < 5; i++) /////////////////////هذا part2 يظهر بيانات الطلاب ع شكل سطور 
             {
                 Console.WriteLine("Student " + (i + 1) + ":");

                 for (int j = 0; j < 3; j++)
                 {
                     Console.WriteLine(subjects[j] + ": " + grades[i, j]);
                 }

                 Console.WriteLine("------------------------");
             }

             Console.ReadLine();*/



            ////////////////////////////////part 3//////نريد نعدل البيانات بشكل مرتب في جدول /////
            Console.WriteLine("\nStudent Grades Table:\n");

            // رأس الجدول
            Console.Write("{0,-12}", "Student");

            for (int j = 0; j < 3; j++)
            {
                Console.Write("{0,-12}", subjects[j]); /////حجز مساحة 12 حرف +ترتيب الأعمدة بشكل مستقيم
            }
            Console.Write("{0,-12}", "Average");

            Console.WriteLine();
            Console.WriteLine("--------------------------------------------------");

            // البيانات
            for (int i = 0; i < 5; i++)
            {
                Console.Write("{0,-12}", "Student " + (i + 1));

                int sum = 0; //  نجمع الدرجات


                for (int j = 0; j < 3; j++)
                {
                    Console.Write("{0,-12}", grades[i, j]);
                    sum += grades[i, j];//الجمع
                }
                double avg = sum / 3.0; //  حساب المتوسط
                Console.Write("{0,-12}", avg); //  طباعته في نفس الصف

                Console.WriteLine();
            }

        }
    }
}