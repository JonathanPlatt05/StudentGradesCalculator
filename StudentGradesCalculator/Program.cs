

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("** Student Grade Calculator **");

        // 1. Get student full name
        Console.Write("Enter student's full name: ");
        var fullName = Console.ReadLine();

        // Capitalise first letter of first name and surname
        var nameParts = fullName.Split(' ');

        var firstName = char.ToUpper(nameParts[0][0]) + nameParts[0].Substring(1).ToLower();
        var surname = char.ToUpper(nameParts[1][0]) + nameParts[1].Substring(1).ToLower();

        var formattedName = firstName + " " + surname;

        // 2. Get three scores
        Console.Write("Enter score 1 (out of 100): ");
        var score1 = Convert.ToDouble(Console.ReadLine());

        Console.Write("Enter score 2 (out of 100): ");
        var score2 = Convert.ToDouble(Console.ReadLine());

        Console.Write("Enter score 3 (out of 100): ");
        var score3 = Convert.ToDouble(Console.ReadLine());

        // 3. Calculate average
        var average = (score1 + score2 + score3) / 3;

        // 4. Determine grade
        var grade = "";

        if (average >= 90)
            grade = "A";
        else if (average >= 80)
            grade = "B";
        else if (average >= 70)
            grade = "C";
        else if (average >= 60)
            grade = "D";
        else
            grade = "F";

        // 5. Display results
        Console.WriteLine("\n** Grade Report **");
        Console.WriteLine("Student Name: " + formattedName);
        Console.WriteLine("Scores: " + score1 + "%, " + score2 + "%, " + score3 + "%");
        Console.WriteLine("Average Score: " + average.ToString("F2") + "%");
        Console.WriteLine("Final Grade: " + grade);

        Console.ReadLine();
    }
}
