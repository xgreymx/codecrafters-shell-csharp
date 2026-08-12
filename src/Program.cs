using CodeCrafters.Shell.src.Utils;

class Program
{
    static void Main()
    {
        string ECHO = "echo ";
        string TYPE = "type ";
        string[] availableCommands = ["exit", "echo", "type"];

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

            if (input.StartsWith(TYPE))
            {
                string command = input.Remove(0, TYPE.Length);

                if (availableCommands.Contains(command))
                {
                    Console.WriteLine($"{input.Remove(0, TYPE.Length)} is a shell builtin");
                    continue;
                }
                else
                {
                    Console.WriteLine($"{command}: not found");
                    continue;
                }
            }


            Console.WriteLine($"{input}: command not found");
        }
    }
}
