using System;

class Program
{
    static void Main()
    {
        Marks();
    }

    public static void Marks()
    {
        Console.Write("Enter Name: ");
        string name = GetValidName();

        Console.Write("Enter Subject 1: ");
        int subject1 = GetValidMark();

        Console.Write("Enter Subject 2: ");
        int subject2 = GetValidMark();

        Console.Write("Enter Subject 3: ");
        int subject3 = GetValidMark();

        int total = Sum(subject1, subject2, subject3);
        double average = Average(total, 3);
        string result = Result(average);

        string time = ResultTime();

        Console.WriteLine("");
        Console.WriteLine("===== Student Results =====");
        Console.WriteLine($"Student name: {name}");
        Console.WriteLine($"Total Marks: {total}");
        Console.WriteLine($"Average: {average:F2}");
        Console.WriteLine($"Result: {result}");
        Console.WriteLine($"Result Issued At: {time}");
    }

    static string GetValidName()
    {
        string name = Console.ReadLine();
        while (string.IsNullOrWhiteSpace(name))
        {
            Console.Write("Name cannot be empty. Enter Name: ");
            name = Console.ReadLine();
        }
        return name;
    }

    static int GetValidMark()
    {
        while (true)
        {
            if (int.TryParse(Console.ReadLine(), out int mark) && mark >= 0 && mark <= 100)
            {
                return mark;
            }
            Console.Write("Invalid input. Enter a mark between 0 and 100: ");
        }
    }

    public static int Sum(int subject1, int subject2, int subject3)
    {
        return subject1 + subject2 + subject3;
    }

    static double Average(int total, int count)
    {
        return (double)total / count;
    }

    static string Result(double average)
    {
        return average >= 50.0 ? "Pass" : "Fail";
    }

    static string ResultTime()
    {
        return DateTime.Now.ToString("dd MMM yyyy HH:mm:ss");
    }
}
