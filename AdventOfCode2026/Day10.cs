using AdventOfCode.Core;
using AdventOfCode.Core.Utils;

namespace AdventOfCode2026;

internal class Day10 : BaseDay<long>
{
    public override async Task<long> Puzzle1(string data)
    {
        var inputs = data.Split("\r\n\r\n")
            .Select(i => i.Split("\r\n").Select(s => s.ToCharArray()).ToArray()).ToList();

        const char robot = '@';
        const char shelter = 'S';
        const char blocked = '#';
        PathFinder<char> pathFinder = new(new PathFinderConfiguration<char>(blocked));
        var results = new List<long>();
        foreach (var map in inputs)
        {
            var robots = map.SelectMany((row, y) => row.Select((cell, x) => (cell, x, y)))
                .Where(t => t.cell == robot)
                .Select(t => new Position(t.x, t.y))
                .ToList();
            var shelters = map.SelectMany((row, y) => row.Select((cell, x) => (cell, x, y)))
                .Where(t => t.cell == shelter)
                .Select(t => new Position(t.x, t.y))
                .ToList();

            var sum = 0L;
            foreach (var robotPos in robots)
            {
                foreach (var shelterPos in shelters)
                {
                    var start = new Position(robotPos.X, robotPos.Y);
                    var endTile = pathFinder.FindEndTilePathScore(map, start, shelterPos);
                    if (endTile != null)
                    {
                        sum += endTile.Distance;
                    }
                }
            }
            results.Add(sum);
        }

        long answer = results.Aggregate((a, b) => a * b);

        return answer;
    }

    public override async Task<long> Puzzle2(string data)
    {
        var inputs = data.Split("\r\n");
        long answer = 0;



        return answer;
    }
}
