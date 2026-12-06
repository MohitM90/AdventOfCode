using System.Diagnostics;

namespace AdventOfCode.Core;

public abstract class BaseDay<T>(bool useExample2 = false)
{
    private string Input { get; set; } = File.ReadAllText("input.txt");
    private string ExampleInput { get; set; } = File.ReadAllText("example.txt");
    private string ExampleInput2 { get; set; } = File.ReadAllText("example2.txt");

    public virtual Task<T> Puzzle1(string data) => throw new NotImplementedException();
    public virtual Task<T> Puzzle1(string data, bool isExample) => Puzzle1(data);
    public virtual Task<T> Puzzle2(string data) => throw new NotImplementedException();
    public virtual Task<T> Puzzle2(string data, bool isExample) => Puzzle2(data);

    public async Task RunAsync()
    {
        if (string.IsNullOrEmpty(ExampleInput) || string.IsNullOrEmpty(Input))
        {
            Console.WriteLine("Input or ExampleInput is null or empty. Please ensure 'input.txt' and 'example.txt' files are present.");
            return;
        }
        Console.WriteLine("--------------------------");
        Console.WriteLine("Example Results:");
        Stopwatch sw = Stopwatch.StartNew();
        Console.WriteLine($"Answer 1: {await Puzzle1(ExampleInput, true)} (Time: {sw})");
        sw.Restart();
        Console.WriteLine($"Answer 2: {await Puzzle2(useExample2 ? ExampleInput2 : ExampleInput, true)} (Time: {sw})");
        Console.WriteLine("--------------------------");
        Console.WriteLine("Puzzle Results:");
        sw.Restart();
        Console.WriteLine($"Answer 1: {await Puzzle1(Input, false)} (Time: {sw})");
        sw.Restart();
        Console.WriteLine($"Answer 2: {await Puzzle2(Input, false)} (Time: {sw})");
        Console.WriteLine("--------------------------");
    }
}
