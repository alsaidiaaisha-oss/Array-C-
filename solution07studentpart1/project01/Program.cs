namespace project01
{
    internal class Program
    {
        static void Main(string[] args)
        {    //part1
            string[] students = new string[5];

            // إدخال الأسماء
            for (int i = 0; i < students.Length; i++)
            {
                Console.Write("Enter student name: ");
                students[i] = Console.ReadLine();
            }

            Console.WriteLine("//////////////////////////////////////");

            // طباعة الأسماء
            foreach (string name in students)
            {
                Console.WriteLine(name);
            }

            Console.ReadLine();

           
                 
        }
    }
}
