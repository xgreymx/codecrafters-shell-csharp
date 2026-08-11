using CodeCrafters.Shell.src.Utils;

class Program
{
    static void Main()
    {
        while (true)
        {
            string input = REPL.Input();

            if (input == "exit")
            {
                break;
            }

            Console.WriteLine($"{input}: command not found");
        }
    }
}
