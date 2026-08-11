using CodeCrafters.Shell.src.Utils;

class Program
{
    static void Main()
    {
        string ECHO = "echo ";

        while (true)
        {
            string input = REPL.Input();

            if (input == "exit")
            {
                break;
            }

            if (input.StartsWith(ECHO))
            {


                Console.WriteLine(input.Remove(0, ECHO.Length));
                continue;
            }

            Console.WriteLine($"{input}: command not found");
        }
    }
}
