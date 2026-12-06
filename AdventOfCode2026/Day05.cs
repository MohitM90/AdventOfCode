using AdventOfCode.Core;

namespace AdventOfCode2026;

internal class Day05 : BaseDay<long>
{
    public override async Task<long> Puzzle1(string data)
    {
        var inputs = data.Split(" ").Prepend("").ToList();

        var results = new HashSet<long>();
        for (int x = 0; x < inputs.Count; x++)
        {
            for (int y = 0; y < inputs.Count; y++)
            {
                for (int z = 0; z < inputs.Count; z++)
                {
                    results.Add(long.Parse(Process(Process(Process("0", inputs[x]), inputs[y]), inputs[z])));
                }
            }
        }

        long answer = results.Sum();
        return answer;
    }

    public override async Task<long> Puzzle2(string data)
    {
        var inputs = data.Split(" ");
        var results = new HashSet<string>
        {
            "0"
        };
        Press("0", [.. inputs], results);
        long answer = results.Sum(long.Parse);


        return answer;
    }

    private static void Press(string input, List<string> inputs, HashSet<string> results)
    {
        for (int i = 0; i < inputs.Count; i++)
        {
            var result = Process(input, inputs[i]);
            if (!results.Contains(result) && result.Length < 5)
            {
                results.Add(result);
                Press(result, inputs, results);
            }
        }
    }

    private static string Process(string input, string op)
    {
        if (op == "")
        {
            return input;
        }
        if (op == "[bksp]")
        {
            return input.Length > 1 ? input[..^1] : "0";
        }
        if (op == "[oct]")
        {
            return Convert.ToString(long.Parse(input), 8);
        }
        if (op.StartsWith("[*"))
        {
            var multiplier = int.Parse(op[2..^1]);
            return (long.Parse(input) * multiplier).ToString();
        }
        if (op.StartsWith("[/"))
        {
            var divisor = int.Parse(op[2..^1]);
            return (long.Parse(input) / divisor).ToString();
        }
        if (op.Contains("->"))
        {
            var parts = op.Split("->");
            var from = parts[0][1..];
            var to = parts[1][..^1];
            return input.Replace(from, to);
        }
        if (long.TryParse(op[1..^1], out long num))
        {
            return input == "0" ? num.ToString() : input + num.ToString();
        }
        return input;
    }    
}
