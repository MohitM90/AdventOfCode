using AdventOfCode.Core;

namespace AdventOfCode2026;

internal class Day06 : BaseDay<string>
{
    public override async Task<string> Puzzle1(string data)
    {
        var inputs = data.Split("\r\n");
        var connections = BuildConnections(inputs);

        var size = GetSize(connections);
        var square = new long[(int)size, (int)size];
        FillSquare(connections, square);

        // The answer is the middle
        var mid = (int)size / 2;
        long answer = square[mid, mid];

        return answer.ToString();
    }

    public override async Task<string> Puzzle2(string data, bool isExample)
    {
        var inputs = data.Split("\r\n");
        var connections = BuildConnections(inputs);

        var size = GetSize(connections);
        var square = new long[(int)size, (int)size];
        FillSquare(connections, square);

        (int, int) dst1, dst2, dst3;
        if (isExample)
        {
            dst1 = (11, 20);
            dst2 = (10, 22);
            dst3 = (12, 20);
        }
        else
        {
            dst1 = (47, 30);
            dst2 = (29, 59);
            dst3 = (56, 35);
        }

        var transforms = new List<Func<long[,], long[,]>>()
        {
            s => s,
            s => s.Transpose(),
            s => s.MirrorHorizontal(),
            s => s.MirrorVertical(),
        };

        foreach (var transform in transforms)
        {
            square = transform(square);
            for (int i = 0; i < 3; i++)
            {
                var o1 = FindPosition(square, 1);
                var o2 = FindPosition(square, 2);
                var o3 = FindPosition(square, 3);

                var move = (dst1.Item1 - o1.Item1, dst1.Item2 - o1.Item2);
                var tmp2 = (o2.Item1 + move.Item1, o2.Item2 + move.Item2);
                var tmp3 = (o3.Item1 + move.Item1, o3.Item2 + move.Item2);
                if (tmp2 == dst2 && tmp3 == dst3)
                {
                    if (isExample)
                    {
                        var o7 = FindPosition(square, 7);
                        var dst7 = (o7.Item1 + move.Item1, o7.Item2 + move.Item2);
                        return $"{dst7.Item1},{dst7.Item2}";
                    } 
                    else
                    {
                        var o2026 = FindPosition(square, 2026);
                        var dst2026 = (o2026.Item1 + move.Item1, o2026.Item2 + move.Item2);
                        return $"{dst2026.Item1},{dst2026.Item2}";
                    }
                }

                square = square.Rotate();
            }
            square = square.Rotate();
            square = transform(square);
        }
        
        return "";
    }

    private static Dictionary<long, List<long>> BuildConnections(string[] inputs)
    {
        var connections = new Dictionary<long, List<long>>();
        foreach (var input in inputs)
        {
            var parts = input.Split("-");
            var src = long.Parse(parts[0]);
            var dst = parts[1].Split(",").Select(long.Parse).ToArray();
            if (!connections.TryGetValue(src, out List<long>? value1))
            {
                value1 = [];
                connections[src] = value1;
            }
            value1.AddRange(dst);
            foreach (var d in dst)
            {
                if (!connections.TryGetValue(d, out List<long>? value2))
                {
                    value2 = [];
                    connections[d] = value2;
                }
                value2.Add(src);
            }
        }
        return connections;
    }

    private int GetSize(Dictionary<long, List<long>> connections)
    {
        var corners = connections.Where(x => x.Value.Count == 2).Select(x => x.Key).ToList();
        var corner = corners.First();
        var edges = connections.Where(x => x.Value.Count == 3).ToDictionary(x => x.Key, x => x.Value);
        var path = new List<long>
        {
            corner
        };
        var queue = new Queue<long>();
        queue.Enqueue(corner);
        while (queue.Count > 0)
        {
            var current = queue.Dequeue();
            foreach (var neighbor in connections[current])
            {
                if (path.Contains(neighbor))
                {
                    continue;
                }
                path.Add(neighbor);
                queue.Enqueue(neighbor);
            }
        }

        return (int)Math.Sqrt(path.Count);
    }

    private static void FillSquare(Dictionary<long, List<long>> connections, long[,] square)
    {
        var size = square.GetLength(0);
        var start = connections.First(x => x.Value.Count == 2).Key;
        square[0, 0] = start;

        var queue = new Queue<(long, int, int)>();
        var visited = new HashSet<long>();
        queue.Enqueue((start, 0, 0));
        visited.Add(start);
        while (queue.Count > 0)
        {
            var (current, x, y) = queue.Dequeue();
            foreach (var neighbor in connections[current].OrderBy(n => connections[n].Count))
            {
                if (visited.Contains(neighbor))
                {
                    continue;
                }
                // Find the next available position in the square
                int newX = x;
                int newY = y;
                if (x < size - 1 && square[x + 1, y] == 0)
                {
                    newX = x + 1;
                }
                else if (y < size - 1 && square[x, y + 1] == 0)
                {
                    newY = y + 1;
                }
                else if (x > 0 && square[x - 1, y] == 0)
                {
                    newX = x - 1;
                }
                else if (y > 0 && square[x, y - 1] == 0)
                {
                    newY = y - 1;
                }
                else
                {
                    continue; // No available position
                }
                square[newX, newY] = neighbor;
                visited.Add(neighbor);
                queue.Enqueue((neighbor, newX, newY));
            }
        }
    }

    private static (int, int) FindPosition(long[,] square, long value)
    {
        for (int x = 0; x < square.GetLength(0); x++)
        {
            for (int y = 0; y < square.GetLength(1); y++)
            {
                if (square[x, y] == value)
                {
                    return (x, y);
                }
            }
        }
        return (-1, -1);
    }
}
