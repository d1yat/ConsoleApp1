namespace ConsoleApp1;

public class Program
{
    private const int MinNumber = 1;
    private const int MaxNumber = 5;

    public static void Main(string[] args)
    {
        int targetNumber = Random.Shared.Next(MinNumber, MaxNumber + 1);

        if (!TryReadNumber(
                $"Enter a number between {MinNumber} and {MaxNumber}: ",
                out int guess))
        {
            return;
        }

        while (guess != targetNumber)
        {
            if (!TryReadNumber(
                    $"WRONG!!!{Environment.NewLine}Try another number between {MinNumber} and {MaxNumber}: ",
                    out guess))
            {
                return;
            }
        }

        Console.WriteLine(
            $"MATCH!!!{Environment.NewLine}The value of n is {targetNumber}");
    }

    private static bool TryReadNumber(string prompt, out int value)
    {
        Console.Write(prompt);

        while (true)
        {
            string? input = Console.ReadLine();

            if (input is null)
            {
                Console.WriteLine(
                    $"{Environment.NewLine}Input ended before a valid number was entered.");
                value = 0;
                return false;
            }

            if (int.TryParse(input, out value) &&
                value >= MinNumber &&
                value <= MaxNumber)
            {
                return true;
            }

            Console.Write(
                $"Invalid input. Enter a whole number between {MinNumber} and {MaxNumber}: ");
        }
    }
}

sealed class Person
{
    private static int s_nextId;

    public int Id { get; }
    public string Name { get; }

    public Person(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        Id = Interlocked.Increment(ref s_nextId);
        Name = name;
    }
}
