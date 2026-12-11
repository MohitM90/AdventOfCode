namespace AdventOfCode.Core.Utils;

public class PathFinder<T>(PathFinderConfiguration<T> configuration) where T: struct
{
    public Tile? FindEndTilePathScore(T[][] map, Position start, Position end)
    {
        var startNode = new Tile(start, 0, null);
        var endPosition = end;
        startNode.GoalDistance = GetHeuristic(startNode.Position, endPosition);

        List<Tile> closedTiles = [];
        List<Tile> openTiles = [startNode];
        Tile? result = null;
        while (openTiles.Count > 0)
        {
            var currentTile = openTiles.MinBy(x => x.GoalDistance)!;
            openTiles.Remove(currentTile);
            if (currentTile.Position == endPosition)
            {
                if (currentTile.Distance < (result?.Distance ?? long.MaxValue))
                {
                    result = currentTile;
                }
            }
            closedTiles.Add(currentTile);
            var children = GetChildren(map, currentTile).Where(x => !closedTiles.Contains(x));
            foreach (var child in children)
            {
                var closedChild = closedTiles.FirstOrDefault(c => child.Position == c.Position);
                if (closedChild != null && child.Distance < closedChild.Distance)
                {
                    closedTiles.Remove(closedChild);
                    closedChild = null;
                }
                var openChild = openTiles.FirstOrDefault(c => child.Position == c.Position);
                if (openChild != null && child.Distance < openChild.Distance)
                {
                    openTiles.Remove(openChild);
                    openChild = null;
                }

                if (closedChild == null && openChild == null)
                {
                    child.GoalDistance = child.Distance + GetHeuristic(child.Position, endPosition);
                    openTiles.Add(child);
                }
            }
        }

        return result;
    }

    private long GetHeuristic(Position current, Position end)
    {
        return (Math.Abs(current.X - end.X) + Math.Abs(current.Y - end.Y));
    }

    private List<Tile> GetChildren(T[][] map, Tile currentTile)
    {
        List<Tile> children = [];
        foreach (var direction in new[] { UP, DOWN, LEFT, RIGHT })
        {
            var newPosition = new Position(currentTile.Position.X + direction.X, currentTile.Position.Y + direction.Y);
            if (newPosition.X < 0 || newPosition.X >= map[0].Length || newPosition.Y < 0 || newPosition.Y >= map.Length)
            {
                continue;
            }
            if (EqualityComparer<T>.Default.Equals(map[newPosition.Y][newPosition.X], configuration.BlockedField))
            {
                continue;
            }

            var newTile = new Tile(newPosition, currentTile.Distance + 1, currentTile);
            children.Add(newTile);
        }
        return children;
    }

    private static readonly Position UP = new(0, -1);
    private static readonly Position DOWN = new(0, 1);
    private static readonly Position LEFT = new(-1, 0);
    private static readonly Position RIGHT = new(1, 0);
}

public record PathFinderConfiguration<T>(T BlockedField);

public record Position(int X, int Y);
public record Tile(Position Position, long Distance, Tile? Parent)
{
    public long GoalDistance { get; set; }
}

    