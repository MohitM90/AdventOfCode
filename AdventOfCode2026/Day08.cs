using AdventOfCode.Core;

namespace AdventOfCode2026;

internal class Day08 : BaseDay<string>
{
    public override async Task<string> Puzzle1(string data)
    {
        var inputs = data.Split("\r\n");
        var seed = inputs[0].Split(": ")[1];
        var start = int.Parse(inputs[1].Split(": ")[1]);
        var length = int.Parse(inputs[2].Split(": ")[1]);

        int n = 0;
        while (seed.Length < (start + length))
        {
            var substr = seed.Substring(n, n + 1);
            seed += new string([.. substr.Reverse()]);
            n++;
        }

        var answer = seed.Substring(start - 1, length);

        return answer;
    }

    public override async Task<string> Puzzle2(string data)
    {
        var inputs = data.Split("\r\n");
        string answer = "";



        return answer;
    }
}
