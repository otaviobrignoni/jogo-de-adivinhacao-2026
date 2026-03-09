using System.Net;

internal class Program
{
    private static void Main(string[] args)
    {
        do
        {
            WriteTitle();
            int random = Random.Shared.Next(1, 21);
            if (GetNumber() == random)
            {
                Console.WriteLine("Parabéns, você acertou!");
            }
            else
            {
                Console.WriteLine("Você errou.");
            }
        } while (Continue());
    }
    static void WriteTitle()
    {
        string title = "Jogo de Adivinhacão 2026";
        int MenuWidth = title.Length + 2;
        int padding = (MenuWidth - title.Length) / 2;
        Console.Clear();
        Console.WriteLine("┌" + new string('─', MenuWidth) + "┐");
        Console.WriteLine("│" + title.PadLeft(padding + title.Length).PadRight(MenuWidth) + "│");
        Console.WriteLine("└" + new string('─', MenuWidth) + "┘");
    }
    static bool Continue()
    {
        Console.WriteLine("Pressione ENTER para jogar novamente ou ESC para sair...");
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
    static int GetNumber()
    {
        int num;
        WriteTitle();
        Console.Write("Digite um número (1, 20): ");
        while (!int.TryParse(Console.ReadLine(), out num) || (num <= 1) || (num >= 20))
        {
            WriteTitle();
            Console.Write("Valor inválido. Tente Novamente (1, 20): ");
        }
        return num;
    }
}