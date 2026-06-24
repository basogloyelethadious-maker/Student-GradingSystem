using System;

namespace StudentResultsProcessingSystem
{
    class Student
    {
        public string FullName;
        public string StudentID;
        public string Programme;
        public string Level;

        public int Programming;
        public int Database;
        public int Networks;
        public int WebDevelopment;
        public int Mathematics;

        public int Total;
        public double Average;
        public string Grade;
        public string Status;
    }

    class Program
    {
        static Student[] students = new Student[3];
        static bool dataEntered = false;

        static void Main(string[] args)
        {
            int choice;

            do
            {
                Console.Clear();
                Console.WriteLine("==============================================");
                Console.WriteLine("     STUDENT RESULTS PROCESSING SYSTEM");
                Console.WriteLine("==============================================");
                Console.WriteLine("1. Enter Student Results");
                Console.WriteLine("2. View Student Report");
                Console.WriteLine("3. Exit");
                Console.WriteLine("==============================================");
                Console.Write("Choose an option: ");

                while (!int.TryParse(Console.ReadLine(), out choice))
                {
                    Console.Write("Invalid choice. Enter again: ");
                }

                switch (choice)
                {
                    case 1:
                        EnterStudentResults();
                        break;

                    case 2:
                        ViewStudentReport();
                        break;

                    case 3:
                        Console.WriteLine("\nThank you for using the Student Results Processing System.");
                        break;

                    default:
                        Console.WriteLine("\nInvalid option.");
                        Pause();
                        break;
                }

            } while (choice != 3);
        }

        static void EnterStudentResults()
        {
            Console.Clear();

            for (int i = 0; i < students.Length; i++)
            {
                Console.WriteLine($"\n========== Enter Details for Student {i + 1} ==========");

                Student student = new Student();

                Console.Write("Enter Full Name: ");
                student.FullName = Console.ReadLine();

                Console.Write("Enter Student ID: ");
                student.StudentID = Console.ReadLine();

                Console.Write("Enter Programme: ");
                student.Programme = Console.ReadLine();

                Console.Write("Enter Level: ");
                student.Level = Console.ReadLine();

                Console.WriteLine("\nEnter Course Scores");

                student.Programming =
                    GetValidScore("Programming with C#: ");

                student.Database =
                    GetValidScore("Database Systems: ");

                student.Networks =
                    GetValidScore("Computer Networks: ");

                student.WebDevelopment =
                    GetValidScore("Web Development: ");

                student.Mathematics =
                    GetValidScore("Mathematics for Computing: ");

                // Calculations
                student.Total =
                    student.Programming +
                    student.Database +
                    student.Networks +
                    student.WebDevelopment +
                    student.Mathematics;

                student.Average = student.Total / 5.0;

                // Grade
                if (student.Average >= 80)
                    student.Grade = "A";
                else if (student.Average >= 70)
                    student.Grade = "B";
                else if (student.Average >= 60)
                    student.Grade = "C";
                else if (student.Average >= 50)
                    student.Grade = "D";
                else
                    student.Grade = "F";

                // Status
                if (student.Average >= 50)
                    student.Status = "Passed";
                else
                    student.Status = "Failed";

                students[i] = student;
            }

            dataEntered = true;

            Console.WriteLine("\nStudent records saved successfully.");
            Pause();
        }

        static void ViewStudentReport()
        {
            Console.Clear();

            if (!dataEntered)
            {
                Console.WriteLine("No student records available.");
                Pause();
                return;
            }

            Console.WriteLine("==============================================");
            Console.WriteLine("         STUDENT RESULTS REPORT");
            Console.WriteLine("==============================================");

            foreach (Student student in students)
            {
                Console.WriteLine("\n----------------------------------------------");
                Console.WriteLine($"Student Name: {student.FullName}");
                Console.WriteLine($"Student ID: {student.StudentID}");
                Console.WriteLine($"Programme: {student.Programme}");
                Console.WriteLine($"Level: {student.Level}");

                Console.WriteLine("\nCourse Scores");
                Console.WriteLine($"Programming with C#:      {student.Programming}");
                Console.WriteLine($"Database Systems:         {student.Database}");
                Console.WriteLine($"Computer Networks:        {student.Networks}");
                Console.WriteLine($"Web Development:          {student.WebDevelopment}");
                Console.WriteLine($"Mathematics for Computing:{student.Mathematics}");

                Console.WriteLine("\nResults");
                Console.WriteLine($"Total Score:   {student.Total}");
                Console.WriteLine($"Average Score: {student.Average:F2}");
                Console.WriteLine($"Grade:         {student.Grade}");
                Console.WriteLine($"Status:        {student.Status}");
                Console.WriteLine("----------------------------------------------");
            }

            Pause();
        }

        static int GetValidScore(string courseName)
        {
            int score;

            while (true)
            {
                Console.Write(courseName);

                if (int.TryParse(Console.ReadLine(), out score))
                {
                    if (score >= 0 && score <= 100)
                    {
                        return score;
                    }
                }

                Console.WriteLine(
                    "Invalid score. Score must be between 0 and 100.");
            }
        }

        static void Pause()
        {
            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }
    }
}