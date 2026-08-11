class Program
{
    static void Main()
    {
        Console.Write("$ ");
        string inputCommand = Console.ReadLine() ?? "xyz";

        Console.WriteLine($"{inputCommand}: command not found");
    }
}
