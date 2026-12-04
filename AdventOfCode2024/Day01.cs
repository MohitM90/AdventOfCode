using AdventOfCode.Core;

namespace AdventOfCode2024;

internal class Day01 : BaseDay<long>
{

    public override async Task<long> Puzzle1(string data)
    {
        int answer = 0;

        var inputs = data.Split("\r\n").Select(s => s.Split("   "));
        var list1 = inputs.Select(s => int.Parse(s[0]));
        var list2 = inputs.Select(s => int.Parse(s[1]));
        list1 = list1.Order();
        list2 = list2.Order();

        answer = list1.Zip(list2, (a, b) => Math.Abs(a - b)).Sum();

        return answer;
    }

    public override async Task<long> Puzzle2(string data)
    {
        int answer = 0;

        var inputs = data.Split("\r\n").Select(s => s.Split("   "));
        var list1 = inputs.Select(s => int.Parse(s[0]));
        var list2 = inputs.Select(s => int.Parse(s[1]));
        list1 = list1.Order();
        list2 = list2.Order();

        answer = list1.Select(a => a * list2.Where(b => a == b).Count()).Sum();

        return answer;
    }
}
