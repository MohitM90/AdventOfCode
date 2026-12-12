using AdventOfCode.Core;

namespace AdventOfCode2026;

internal class Day12 : BaseDay<long>
{
    public override async Task<long> Puzzle1(string data)
    {
        var inputs = data.Split("\r\n\r\n\r\n");
        var rooms = new Dictionary<char, Room>();
        foreach (var roomData in inputs)
        {
            var lines = roomData.Split("\r\n\r\n");
            var name = lines[0][6];
            var recursiveMap = lines[1].Split("\r\n").Select(x => x.ToCharArray()).ToArray();
            var mundaneMap = lines[2].Split("\r\n").Select(x => x.ToCharArray()).ToArray();
            rooms[name] = new Room(name, recursiveMap, mundaneMap);
        }
        GetCharAtPosition(rooms, 9765626, 0);
        long answer = 0;



        return answer;
    }

    public override async Task<long> Puzzle2(string data)
    {
        var inputs = data.Split("\r\n");
        long answer = 0;



        return answer;
    }

    private char GetCharAtPosition(Dictionary<char, Room> rooms, int x, int y)
    {
        var current = rooms['T'];
        var size = current.RecursiveMap.Length;

        for (int i = 9; i > 0; i--)
        {
            var rootIndexX = (int)(x / Math.Pow(size, i)) % size;
            var rootIndexY = (int)(y / Math.Pow(size, i)) % size;
            current = rooms[current.RecursiveMap[rootIndexY][rootIndexX]];
        }

        x = x % size;
        y = y % size;
        return current.MundaneMap[y][x];
    }

    private static double NthRoot(double a, int n)
    {
        return Math.Pow(a, 1.0 / n);
    }

    private class Room
    {
        public char Name { get; init; }
        public char[][] RecursiveMap { get; init; }

        public char[][] MundaneMap { get; init; }

        public Room(char name, char[][] recursiveMap, char[][] mundaneMap)
        {
            Name = name;
            RecursiveMap = recursiveMap;
            MundaneMap = mundaneMap;
        }

    }

    
}
