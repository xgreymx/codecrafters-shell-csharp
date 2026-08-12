namespace CodeCrafters.Shell.src.Utils
{
    public static class REPL
    {
        public static string Input()
        {
            Console.Write("$ ");
            string input = Console.ReadLine() ?? "";
            return input.Trim().ToLower();
        }
    }
}
