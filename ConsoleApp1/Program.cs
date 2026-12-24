namespace ConsoleApp1;

public class Program
{
    private const int MinNumber = 1;
    private const int MaxNumber = 10;
    private const string QuitHint = "ketik 'q' untuk keluar";

    private enum GuessStatus
    {
        Ok,
        Quit,
        EndOfInput,
    }

    public static void Main(string[] args)
    {
        while (true)
        {
            int targetNumber = Random.Shared.Next(MinNumber, MaxNumber + 1);

            GuessStatus status = AskForGuess(
                string.Format("Masukkan angka {0}-{1}", MinNumber, MaxNumber),
                out int guess);

            while (status == GuessStatus.Ok && guess != targetNumber)
            {
                WriteColored("Salah", ConsoleColor.Red);
                status = AskForGuess(
                    string.Format(". Coba angka {0}-{1} lagi", MinNumber, MaxNumber),
                    out guess);
            }

            if (status != GuessStatus.Ok)
            {
                return;
            }

            WriteColored("Benar", ConsoleColor.Green);
            Console.Write(string.Format(". Angkanya {0}.", targetNumber));
            Console.WriteLine();

            if (!AskToPlayAgain())
            {
                Console.WriteLine("Permainan berakhir.");
                return;
            }
        }
    }

    private static bool AskToPlayAgain()
    {
        Console.Write("Main lagi [y/N]? ");

        while (true)
        {
            string? input = Console.ReadLine();

            if (input is null)
            {
                return false;
            }

            string answer = input.Trim();

            if (answer.Length == 0 ||
                string.Equals(answer, "n", StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            if (string.Equals(answer, "y", StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }

            Console.Write("Jawab 'y' untuk main lagi atau 'n' untuk berhenti: ");
        }
    }

    private static GuessStatus AskForGuess(string message, out int value)
    {
        WritePrompt(message);

        while (true)
        {
            string? input = Console.ReadLine();

            if (input is null)
            {
                Console.WriteLine("Input berakhir.");
                value = 0;
                return GuessStatus.EndOfInput;
            }

            if (string.Equals(input.Trim(), "q", StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine("Permainan berakhir.");
                value = 0;
                return GuessStatus.Quit;
            }

            if (int.TryParse(input, out value) &&
                value >= MinNumber &&
                value <= MaxNumber)
            {
                return GuessStatus.Ok;
            }

            WritePrompt(
                string.Format("Masukkan bilangan bulat {0}-{1}", MinNumber, MaxNumber));
        }
    }

    private static void WritePrompt(string message)
    {
        Console.Write(message);
        Console.Write(" (");
        WriteColored(QuitHint, ConsoleColor.DarkGray);
        Console.Write("): ");
    }

    private static void WriteColored(string text, ConsoleColor color)
    {
        Console.ForegroundColor = color;
        Console.Write(text);
        Console.ResetColor();
    }
}
