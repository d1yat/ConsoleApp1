namespace ConsoleApp1;

public class Program
{
    private const int MinNumber = 1;
    private const int MaxNumber = 5;

    public static void Main(string[] args)
    {
        int targetNumber = Random.Shared.Next(MinNumber, MaxNumber + 1);

        if (!TryReadNumber(
                string.Format("Masukkan angka {0}-{1}: ", MinNumber, MaxNumber),
                out int guess))
        {
            return;
        }

        while (guess != targetNumber)
        {
            if (!TryReadNumber(
                    string.Format("Salah. Coba angka {0}-{1} lagi: ", MinNumber, MaxNumber),
                    out guess))
            {
                return;
            }
        }

        Console.WriteLine(string.Format("Benar. Angkanya {0}.", targetNumber));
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
                string.Format("Masukkan bilangan bulat {0}-{1}: ", MinNumber, MaxNumber));
        }
    }
}
