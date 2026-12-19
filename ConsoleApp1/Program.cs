namespace ConsoleApp1;

public class Program
{
    private const int MinNumber = 1;
    private const int MaxNumber = 5;

    public static void Main(string[] args)
    {
        int targetNumber = Random.Shared.Next(MinNumber, MaxNumber + 1);

        if (!TryReadNumber(
                $"Masukkan angka {MinNumber}-{MaxNumber}: ",
                out int guess))
        {
            return;
        }

        while (guess != targetNumber)
        {
            if (!TryReadNumber(
                    $"Salah. Coba angka {MinNumber}-{MaxNumber} lagi: ",
                    out guess))
            {
                return;
            }
        }

        Console.WriteLine($"Benar. Angkanya {targetNumber}.");
    }

    private static bool TryReadNumber(string prompt, out int value)
    {
        Console.Write(prompt);

        while (true)
        {
            string? input = Console.ReadLine();

            if (input is null)
            {
                Console.WriteLine("Input berakhir.");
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
                $"Masukkan bilangan bulat {MinNumber}-{MaxNumber}: ");
        }
    }
}
