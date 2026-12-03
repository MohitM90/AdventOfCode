using System.ComponentModel.Design.Serialization;

namespace AdventOfCode2026;

internal class Day03 : BaseDay<long>
{
    public override async Task<long> Puzzle1(string data)
    {
        long answer = 0;
        var map = data.Split("\r\n").Select(s => s.ToCharArray()).ToArray();

        for (int y = 0; y < map.Length; y++)
        {
            for (int x = 0; x < map[y].Length; x++)
            {
                if (map[y][x] != '#')
                {
                    continue;
                }

                for (int x2 = x + 1; x2 < map[y].Length; x2++)
                {
                    if (map[y][x2] != '#')
                    {
                        continue;
                    }

                    var distance = x2 - x;
                    if (y + distance >= map.Length)
                    {
                        break;
                    }

                    if (map[y + distance][x] == '#' && map[y + distance][x2] == '#')
                    {
                        answer++;
                    }
                }
            }
        }

        return answer;
    }

    public override async Task<long> Puzzle2(string data)
    {
        long answer = 0;
        var map = data.Split("\r\n").Select(s => s.ToCharArray()).ToArray();

        for (int y = 0; y < map.Length; y++)
        {
            for (int x = 0; x < map[y].Length; x++)
            {
                if (map[y][x] != '#')
                {
                    continue;
                }

                for (int y2 = y; y2 < map.Length; y2++)
                {
                    for (int x2 = x + 1; x2 < map[y].Length; x2++)
                    {
                        if (map[y2][x2] != '#')
                        {
                            continue;
                        }

                        var dx = x2 - x;
                        var dy = y2 - y;

                        var x3 = x - dy;
                        var y3 = y + dx;

                        var x4 = x2 - dy;
                        var y4 = y2 + dx;

                        if (x3 < 0 || x3 >= map[y].Length || y3 < 0 || y3 >= map.Length ||
                            x4 < 0 || x4 >= map[y].Length || y4 < 0 || y4 >= map.Length)
                        {
                            continue;
                        }

                        if (map[y3][x3] == '#' && map[y4][x4] == '#')
                        {
                            answer++;
                        }
                    }
                }
            }
        }

        return answer;
    }

}
