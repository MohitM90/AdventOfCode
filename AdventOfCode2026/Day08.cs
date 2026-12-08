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
        var seed = inputs[0].Split(": ")[1];
        var initialLength = seed.Length;
        var start = int.Parse(inputs[1].Split(": ")[1]);
        var length = int.Parse(inputs[2].Split(": ")[1]);

        int n = 0;
        var offset = 100000000000000;
        var target = offset + start;
        var maxN = (long)(Math.Sqrt(8 * target + 1) - 1) / 2 + 1;
        var adjustedStart = (int)((long)((maxN * (maxN + 1)) / 2 - offset)) + initialLength - (start + length);
        while (seed.Length < maxN + length + adjustedStart)
        {
            var substr = seed.Substring(n, n + 1);
            seed += new string([.. substr.Reverse()]);
            n++;
        }
        var answer = new string([.. seed.Substring((int)maxN + adjustedStart, length).Reverse()]);

        return answer;
    }
}
