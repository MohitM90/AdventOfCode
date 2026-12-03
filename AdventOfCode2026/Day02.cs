using static System.Runtime.InteropServices.JavaScript.JSType;

namespace AdventOfCode2026;

internal class Day02 : BaseDay<long>
{
    private const string Waypoints = "roygbv";

    public override async Task<long> Puzzle1(string data)
    {
        var input = data;

        long answer = GetWalkedDistance(input);

        return answer;
    }

    public override async Task<long> Puzzle2(string data)
    {
        var distancesFromR = new List<KeyValuePair<char, int>>
        {
            new('r', 6),
            new('v', 5),
            new('b', 4),
            new('g', 3),
            new('y', 2),
            new('o', 1),
        };

        var orderedInput = data.OrderByDescending(x => distancesFromR.First(d => d.Key == x).Value).ToArray();

        long answer = GetWalkedDistance(new string(orderedInput));

        return answer;
    }

    private long GetWalkedDistance(string sequence)
    {
        var distance = 0L;
        int position = 0;
        foreach (var c in sequence)
        {
            do
            {
                position++;
                distance++;
                if (position == Waypoints.Length)
                {
                    position = 0;
                }
            } while (c != Waypoints[position]);
        }
        return distance;
    }
}
