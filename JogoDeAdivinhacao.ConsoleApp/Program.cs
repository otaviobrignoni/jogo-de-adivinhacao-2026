using System.ComponentModel;
using System.Net;

internal class Program
{
    private static void Main(string[] args)
    {
        int attempt = 0;
        int random = Random.Shared.Next(1, 21);
        int number;
        bool run = true;
        do
        {
            attempt++;
            WriteTitle(attempt);

            number = GetNumber(attempt);
            if (number != random && attempt >= 3)
            {
                Console.WriteLine($"O número era {random}.");
                run = Continue();
                random = Random.Shared.Next(1, 21);
                attempt = 0;
                continue;
            }
            if (number == random)
            {
                Console.WriteLine("Parabéns, você acertou!");
            }
            else if (number > random)
            {
                Console.WriteLine("O número digitado é maior que o número sorteado.");
            }
            else if (number < random)
            {
                Console.WriteLine("O número digitado é menor que o número sorteado.");
            }
            else
            {
                Console.WriteLine("Você errou.");
            }

            NextAttempt();

        } while (run);
    }
    static void WriteTitle(int attempt)
    {
        string attemptText = $"    Tentativa {attempt} de 3    ";
        string title = "Jogo de Adivinhacão 2026";
        int MenuWidth = title.Length + 2;
        int padding = (MenuWidth - title.Length) / 2;
        Console.Clear();
        Console.WriteLine("┌" + new string('─', MenuWidth) + "┐");
        Console.WriteLine("│" + title.PadLeft(padding + title.Length).PadRight(MenuWidth) + "│");
        Console.WriteLine("├" + new string('─', MenuWidth) + "┤");
        Console.WriteLine("│" + attemptText.PadLeft(padding + attemptText.Length).PadRight(MenuWidth) + "│");
        Console.WriteLine("└" + new string('─', MenuWidth) + "┘");
    }
    static bool Continue()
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
        Console.Write("Presione ENTER para continuar...");
        while (Console.ReadKey(true).Key != ConsoleKey.Enter) ;
    }
    static int GetNumber(int attempt)
    {
        int num;
        WriteTitle(attempt);
        Console.Write("Digite um número (1, 20): ");
        while (!int.TryParse(Console.ReadLine(), out num) || (num < 1) || (num > 20))
        {
            WriteTitle(attempt);
            Console.Write("Valor inválido. Tente Novamente (1, 20): ");
        }
        return num;
    }
}