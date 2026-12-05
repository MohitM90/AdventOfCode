using AdventOfCode.Core;

namespace AdventOfCode2026;

internal class Day04 : BaseDay<long>
{
    public override async Task<long> Puzzle1(string data)
    {
        var inputs = data.Split("\r\n");

        long answer = 0;
        foreach (var input in inputs)
        {
            answer += GetMinLength(input);
        }

        return answer;
    }

    public override async Task<long> Puzzle2(string data)
    {
        long answer = 0;
        var input = data.Replace("\r\n", "");

        answer = GetMinLength(input);

        return answer;
    }

    private long GetMinLength(string input)
    {
        var chars = input.Distinct().Where(c => c != '?').ToList();

        if (chars.Count <= 1)
        {
            return 1;
        }

        for (int len = chars.Count; len <= input.Length; len++)
        {
            foreach (var c in chars)
            {
                var positions = input.AllIndexesOf(c).Select(p => p.Modulo(len)).Distinct().ToList();
                foreach (var pos in positions)
                {
                    for (int i = pos; i < input.Length; i += len)
                    {
                        if (input[i] != c && input[i] != '?')
                        {
                            goto Next;
                        }
                    }
                }
            }
            return len;
        Next:
            continue;
        }
        return input.Length;
    }
}
