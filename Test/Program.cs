using Test;

internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("Enter String:");
        string input = Console.ReadLine();
        var counter = new CharCounter();
        counter.Count(input);
        counter.PrintInAppearanceOrder();
    }
}