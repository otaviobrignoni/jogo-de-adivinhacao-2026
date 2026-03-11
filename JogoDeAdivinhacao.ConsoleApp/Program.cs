internal class Program
{
    private static void Main(string[] args)
    {
        bool run = true;
        while (run)
        {
            var (attemptAmount, maxNumber) = ConfigureGame(SelectDifficulty(["Fácil", "Médio", "Difícil"]));
            RunGame(attemptAmount, maxNumber, out run);
        }
    }
    static (int attemptAmount, int maxNumber) ConfigureGame(int option)
    {
        return option switch
        {
            0 => (10, 20),
            1 => (5, 50),
            2 => (3, 100),
            _ => (1, 1000)
        };
    }
    static void RunGame(int attemptAmount, int maxNumber, out bool run)
    {
        run = true;
        int score = 1000;
        int random = Random.Shared.Next(1, maxNumber + 1);
        HashSet<int> guessedNumbers = [];
        for (int attempt = 1; attempt <= attemptAmount; attempt++)
        {
            int number = GetNumber(attempt, attemptAmount, maxNumber, guessedNumbers);
            guessedNumbers.Add(number);

            score -= CalculateScorePenalty(Math.Abs(number - random));

            if (number == random)
            {
                Console.WriteLine("Parabéns, você acertou!");
                Console.WriteLine($"Pontuação final: {score}");
                run = ContinuePrompt();
                break;
            }
            if (attempt == attemptAmount)
            {
                Console.WriteLine($"O número era {random}.");
                Console.WriteLine($"Pontuação final: {score}");
                run = ContinuePrompt();
                break;
            }
            if (number > random)
            {
                Console.WriteLine("O número digitado é maior que o número sorteado.");
            }
            else
            {
                Console.WriteLine("O número digitado é menor que o número sorteado.");
            }
            NextAttempt();
        }
    }
    static int CalculateScorePenalty(int diff)
    {
        if (diff > 0 && diff <= 4) return 20;
        if (diff > 4 && diff <= 9) return 50;
        if (diff >= 10) return 100;
        return 0;
    }
    static string Center(string text, int width)
    {
        return text.PadLeft((width + text.Length) / 2).PadRight(width);
    }
    static void WriteTitle(string? subtitle = null)
    {
        string title = "Jogo de Adivinhação 2026";
        int menuWidth = subtitle is null ? title.Length + 2 : Math.Max(title.Length, subtitle.Length) + 2;

        Console.Clear();
        Console.WriteLine("┌" + new string('─', menuWidth) + "┐");
        Console.WriteLine("│" + Center(title, menuWidth) + "│");

        if (subtitle is not null)
        {
            Console.WriteLine("├" + new string('─', menuWidth) + "┤");
            Console.WriteLine("│" + Center(subtitle, menuWidth) + "│");
        }

        Console.WriteLine("└" + new string('─', menuWidth) + "┘");
    }
    static bool ContinuePrompt()
    {
        Console.Write("Pressione ENTER para jogar novamente ou ESC para sair...");
        while (true)
        {
            ConsoleKey key = Console.ReadKey(true).Key;
            switch (key)
            {
                case ConsoleKey.Enter: return true;
                case ConsoleKey.Escape: return false;
                default: break;
            }
        }
    }
    static void NextAttempt()
    {
        Console.Write("Pressione ENTER para continuar...");
        while (Console.ReadKey(true).Key != ConsoleKey.Enter) ;
    }
    static int GetNumber(int attempt, int attemptAmount, int maxNumber, HashSet<int> guessedNumbers)
    {
        int num;
        WriteTitle($"Tentativa {attempt} de {attemptAmount}");
        Console.Write($"Digite um número de 1 a {maxNumber}: ");
        while (!int.TryParse(Console.ReadLine(), out num) || num < 1 || num > maxNumber || guessedNumbers.Contains(num))
        {
            WriteTitle($"Tentativa {attempt} de {attemptAmount}");
            if (guessedNumbers.Contains(num))
                Console.Write($"Você já tentou esse número. Digite outro número de 1 a {maxNumber}: ");
            else
                Console.Write($"Valor inválido. Tente novamente. Digite um número de 1 a {maxNumber}: ");
        }
        return num;
    }
    static int SelectDifficulty(string[] options)
    {
        int selectedIndex = 0;
        ConsoleKey key;
        while (true)
        {
            WriteTitle();
            for (int i = 0; i < options.Length; i++)
            {
                if (i == selectedIndex) Console.WriteLine($"> {options[i]}");
                else Console.WriteLine($"  {options[i]}");
            }
            Console.Write("Selecione a dificuldade desejada com as setas e pressione ENTER...");
            key = Console.ReadKey(true).Key;

            switch (key)
            {
                case ConsoleKey.UpArrow: selectedIndex = (selectedIndex == 0) ? options.Length - 1 : selectedIndex - 1; break;

                case ConsoleKey.DownArrow: selectedIndex = (selectedIndex + 1) % options.Length; break;

                case ConsoleKey.Enter: return selectedIndex;
            }
        }
    }
}

