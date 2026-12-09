using AdventOfCode.Core;

namespace AdventOfCode2026;

internal class Day09() : BaseDay<long>(false)
{
    public override async Task<long> Puzzle1(string data)
    {
        var inputs = data.Split("\r\n");
        char[][] map = inputs.Select(x => x.ToCharArray()).ToArray();
        BuildMap(map);

        long answer = GetCosts(map);
        return answer;
    }

    public override async Task<long> Puzzle2(string data)
    {
        var inputs = data.Split("\r\n");
        long answer = 0;



        return answer;
    }

    private static void BuildMap(char[][] map)
    {
        var changed = true;
        while (changed)
        {
            changed = false;
            for (int y = 0; y < map.Length; y++)
            {
                for (int x = 0; x < map[y].Length; x++)
                {
                    if (map[y][x] != '.')
                    {
                        continue;
                    }

                    if (x == 0 && y == 0)
                    {
                        map[y][x] = 'F';
                        changed = true;
                        continue;
                    }
                    if (x == 0 && y == map.Length - 1)
                    {
                        map[y][x] = 'L';
                        changed = true;
                        continue;
                    }
                    if (x == map[y].Length - 1 && y == 0)
                    {
                        map[y][x] = '7';
                        changed = true;
                        continue;
                    }
                    if (x == map[y].Length - 1 && y == map.Length - 1)
                    {
                        map[y][x] = 'J';
                        changed = true;
                        continue;
                    }

                    if (
                        (map.IsUpOpen(x, y) == Result.True && map.IsRightOpen(x, y) == Result.True) ||
                        (map.IsLeftOpen(x, y) == Result.False && map.IsDownOpen(x, y) == Result.False)
                    )
                    {
                        map[y][x] = 'L';
                        changed = true;
                    }
                    else if (
                        (map.IsUpOpen(x, y) == Result.True && map.IsDownOpen(x, y) == Result.True) ||
                        (map.IsLeftOpen(x, y) == Result.False && map.IsRightOpen(x, y) == Result.False)
                    )
                    {
                        map[y][x] = '|';
                        changed = true;
                    }
                    else if (
                        (map.IsUpOpen(x, y) == Result.True && map.IsLeftOpen(x, y) == Result.True) ||
                        (map.IsRightOpen(x, y) == Result.False && map.IsDownOpen(x, y) == Result.False)
                    )
                    {
                        map[y][x] = 'J';
                        changed = true;
                    }
                    else if (
                        (map.IsRightOpen(x, y) == Result.True && map.IsDownOpen(x, y) == Result.True) ||
                        (map.IsLeftOpen(x, y) == Result.False && map.IsUpOpen(x, y) == Result.False)
                    )
                    {
                        map[y][x] = 'F';
                        changed = true;
                    }
                    else if (
                        (map.IsRightOpen(x, y) == Result.True && map.IsLeftOpen(x, y) == Result.True) ||
                        (map.IsUpOpen(x, y) == Result.False && map.IsDownOpen(x, y) == Result.False)
                    )
                    {
                        map[y][x] = '-';
                        changed = true;
                    }
                    else if (
                        (map.IsDownOpen(x, y) == Result.True && map.IsLeftOpen(x, y) == Result.True) ||
                        (map.IsUpOpen(x, y) == Result.False && map.IsRightOpen(x, y) == Result.False)
                    )
                    {
                        map[y][x] = '7';
                        changed = true;
                    }
                }
            }
        }
    }

    private Result BuildLoop(char[][] map, (int x, int y) pos, List<(int x, int y)> visited)
    {
        var turns = new Queue<(int x, int y)>();
        if (map[pos.y][pos.x] == 'F')
        {
            turns.Enqueue((pos.x + 1, pos.y));
            turns.Enqueue((pos.x, pos.y + 1));
        }
        else if (map[pos.y][pos.x] == '7')
        {
            turns.Enqueue((pos.x, pos.y + 1));
            turns.Enqueue((pos.x - 1, pos.y));
        }
        else if (map[pos.y][pos.x] == 'L')
        {
            turns.Enqueue((pos.x + 1, pos.y));
            turns.Enqueue((pos.x, pos.y - 1));
        }
        else if (map[pos.y][pos.x] == 'J')
        {
            turns.Enqueue((pos.x - 1, pos.y));
            turns.Enqueue((pos.x, pos.y - 1));
        }
        else if (map[pos.y][pos.x] == '|')
        {
            turns.Enqueue((pos.x, pos.y + 1));
            turns.Enqueue((pos.x, pos.y - 1));
        }
        else if (map[pos.y][pos.x] == '-')
        {
            turns.Enqueue((pos.x + 1, pos.y));
            turns.Enqueue((pos.x - 1, pos.y));
        }
        else if (map[pos.y][pos.x] == '.')
        {
            turns.Enqueue((pos.x + 1, pos.y));
            turns.Enqueue((pos.x, pos.y + 1));
            turns.Enqueue((pos.x - 1, pos.y));
            turns.Enqueue((pos.x, pos.y - 1));
        }

        while (turns.Count > 0)
        {
            var nextPos = turns.Dequeue();
            if (visited.Contains(nextPos))
            {
                continue;
            }
            visited.Add(nextPos);
            var result = BuildLoop(map, nextPos, visited);
            if (result == Result.False)
            {
                visited.Remove(nextPos);
            }
        }

    }

    private static long GetCosts(char[][] map)
    {
        var costs = new Dictionary<char, int>
        {
            { '|', 2 },
            { '-', 3 },
            { 'F', 5 },
            { '7', 7 },
            { 'L', 11 },
            { 'J', 13 },
            { '.', 0 },
            { '#', 0 }
        };

        long answer = 0;
        for (int y = 0; y < map.Length; y++)
        {
            for (int x = 0; x < map[y].Length; x++)
            {
                answer += costs[map[y][x]] * (1 + x * 1000 + y);
            }
        }

        return answer;
    }
}

internal static class Day09Extensions
{
    internal static Result IsLeftOpen(this char[][] map, int x, int y)
    {
        if (x == 0)
        {
            return Result.False;
        }
        if (map[y][x - 1] == '.')
        {
            return Result.Unknown;
        }
        return map[y][x - 1] is '-' or 'L' or 'F' ? Result.True : Result.False;
    }

    internal static Result IsRightOpen(this char[][] map, int x, int y)
    {
        if (x == map[y].Length - 1)
        {
            return Result.False;
        }
        if (map[y][x + 1] == '.')
        {
            return Result.Unknown;
        }
        return map[y][x + 1] is '-' or '7' or 'J' ? Result.True : Result.False;
    }
    internal static Result IsUpOpen(this char[][] map, int x, int y)
    {
        if (y == 0)
        {
            return Result.False;
        }
        if (map[y - 1][x] == '.')
        {
            return Result.Unknown;
        }
        return map[y - 1][x] is '|' or '7' or 'F' ? Result.True : Result.False;
    }
    internal static Result IsDownOpen(this char[][] map, int x, int y)
    {
        if (y == map.Length - 1)
        {
            return Result.False;
        }
        if (map[y + 1][x] == '.')
        {
            return Result.Unknown;
        }
        return map[y + 1][x] is '|' or 'L' or 'J' ? Result.True : Result.False;
    }
}

internal enum Result
{
    True,
    False,
    Unknown
}