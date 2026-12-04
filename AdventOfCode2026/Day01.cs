using AdventOfCode.Core;

namespace AdventOfCode2026;

internal class Day01 : BaseDay<long>
{
    public override async Task<long> Puzzle1(string data)
    {
        long answer = 0;
        var inputs = data.Split("\r\n")
            .Select(x => long.Parse(x))
            .GroupBy(x => x)
            .OrderByDescending(x => x.Count())
            .ToArray();

        answer = inputs[0].Key * inputs[1].Key * inputs[2].Key;

        return answer;
    }

    public override async Task<long> Puzzle2(string data)
    {
        long answer = 0;
        var inputs = data.Split("\r\n")
            .Select(x => long.Parse(x))
            .GroupBy(x => x)
            .OrderBy(x => x.Count())
            .ToArray();

        answer = inputs[0].Key * inputs[1].Key * inputs[2].Key;



        return answer;
    }
}
