using System;

namespace AdvancedArray2
{
    class Program
    {
        static void Main(string[] args)
        {
            int[,] marks = new int[3, 4];

            for (int student = 0; student < marks.GetLength(0); student++)
            {
                Console.WriteLine($"Entering marks for Student {student + 1}:");
                for (int assesment = 0; assesment < marks.GetLength(1); assesment++)
                {
                    while (true)
                    {
                        Console.WriteLine($"Enter marks for Assessment {assesment + 1}:");
                        string input = Console.ReadLine();
                        if (int.TryParse(input, out int mark) && mark >= 0 && mark <= 100)
                        {
                            marks[student, assesment] = mark;
                            break;
                    }

                        Console.WriteLine("Invalid input. Please enter a valid mark between 0 and 100.");
                    }
                }
            }

            int total = 0;
        int atLeastFiftyCount = 0;

        Console.WriteLine("\nCompleted Marks Grid:");
        for (int student = 0; student < marks.GetLength(0); student++)
        {
            Console.Write($"Student {student + 1}: ");
            for (int assessment = 0; assessment < marks.GetLength(1); assessment++)
            {
                int currentMark = marks[student, assessment];
                Console.Write($"{currentMark,4}");

                total += currentMark;
                if (currentMark >= 50)
                {
                    atLeastFiftyCount++;
                }
            }
            Console.WriteLine();
        }

        double average = (double)total / marks.Length;

        Console.WriteLine($"\nOverall Average: {average:F2}");
        Console.WriteLine($"Marks at least 50: {atLeastFiftyCount}");


        }
    }
}