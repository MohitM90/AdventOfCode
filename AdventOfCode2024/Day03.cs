using AdventOfCode.Core;
using System.Text.RegularExpressions;

namespace AdventOfCode2024;

internal class Day03 : BaseDay<long>
{
    public override async Task<long> Puzzle1(string data)
    {
        int answer = 0;

        var inputs = Regex.Matches(data, "mul\\((\\d{1,3}),(\\d{1,3})\\)");

        answer = inputs.Select(m => int.Parse(m.Groups[1].Value) * int.Parse(m.Groups[2].Value)).Sum();

        return answer;
    }

    public override async Task<long> Puzzle2(string data)
    {
        int answer = 0;

        var inputs = Regex.Matches("do()" + data, "do\\(\\).*?(?:mul\\(\\d{1,3},\\d{1,3}\\)).*?(?:don't\\(\\)|$)", RegexOptions.Singleline);

        foreach (Match m in inputs)
        {
            var groups = Regex.Matches(m.Value, "mul\\((\\d{1,3}),(\\d{1,3})\\)");
            answer += groups.Select(m => int.Parse(m.Groups[1].Value) * int.Parse(m.Groups[2].Value)).Sum();
        }

        return answer;
    }
}
