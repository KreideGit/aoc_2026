using System.Numerics;
using System.Text;
 
namespace aoc_2026;
 
public enum TileConnection : byte
{
    LeftRight = 0,
    UpDown = 1,
    UpLeft = 2,
    UpRight = 3,
    DownLeft = 4,
    DownRight = 5
}
 
public enum Direction : byte
{
    Up = 0,
    Down = 1,
    Left = 2,
    Right = 3
}
 
public struct ObstacleTile
{
    public override string ToString()
    {
        return "#";
    }
 
    public static bool TryParse(char c, out ObstacleTile? tile)
    {
        if (c == '#')
        {
            tile = new ObstacleTile();
            return true;
        }
 
        tile = null;
        return false;
    }
}
 
public struct UnknownTile()
{
    public byte PossibleConnections = 63;
 
    public override string ToString()
    {
        return ".";
    }
 
    public static bool TryParse(char c, out UnknownTile? tile)
    {
        if (c == '.')
        {
            tile = new UnknownTile();
            return true;
        }
 
        tile = null;
        return false;
    }
}
 
public struct KnownTile
{
    public TileConnection Connection;
 
    public override string ToString()
    {
        return Connection switch
        {
            TileConnection.LeftRight => "-",
            TileConnection.UpDown => "|",
            TileConnection.UpLeft => "J",
            TileConnection.UpRight => "L",
            TileConnection.DownLeft => "7",
            TileConnection.DownRight => "F",
            _ => throw new ArgumentOutOfRangeException()
        };
    }
 
    public static bool TryParse(char c, out KnownTile? tile)
    {
        TileConnection? connection = c switch
        {
            '-' => TileConnection.LeftRight,
            '|' => TileConnection.UpDown,
            'J' => TileConnection.UpLeft,
            'L' => TileConnection.UpRight,
            '7' => TileConnection.DownLeft,
            'F' => TileConnection.DownRight,
            _ => null
        };
 
        if (connection is null)
        {
            tile = null;
            return false;
        }
 
        tile = new KnownTile { Connection = connection.Value };
        return true;
    }
}
 
public union Tile1(ObstacleTile, UnknownTile, KnownTile);
 
public struct ReduceTileOperation
{
    public int X;
    public int Y;
    public byte Removed;
 
    public void Apply(Tile1[,] tiles)
    {
        if (tiles[X, Y] is UnknownTile u)
        {
            tiles[X, Y] = new UnknownTile { PossibleConnections = (byte)(u.PossibleConnections & ~Removed) };
        }
    }
 
    public void Undo(Tile1[,] tiles)
    {
        if (tiles[X, Y] is UnknownTile u)
        {
            tiles[X, Y] = new UnknownTile { PossibleConnections = (byte)(u.PossibleConnections | Removed) };
        }
    }
}
 
public struct DeduceTileOperation
{
    public int X;
    public int Y;
    public byte OldConnections;
    public TileConnection Connection;
 
    public void Apply(Tile1[,] tiles)
    {
        tiles[X, Y] = new KnownTile { Connection = Connection };
    }
 
    public void Undo(Tile1[,] tiles)
    {
        tiles[X, Y] = new UnknownTile { PossibleConnections = OldConnections };
    }
}
 
public struct GuessTileOperation
{
    public int X;
    public int Y;
    public byte OldConnections;
    public TileConnection Connection;
 
    public void Apply(Tile1[,] tiles)
    {
        tiles[X, Y] = new KnownTile { Connection = Connection };
    }
 
    public void Undo(Tile1[,] tiles)
    {
        tiles[X, Y] = new UnknownTile { PossibleConnections = OldConnections };
    }
}
 
public union TileOperation(ReduceTileOperation, DeduceTileOperation, GuessTileOperation);
 
public class TileGrid
{
    private const byte AllShapes = 0b111111;
 
    private const byte ConnectsUp = (1 << (byte)TileConnection.UpDown)
                                    | (1 << (byte)TileConnection.UpLeft)
                                    | (1 << (byte)TileConnection.UpRight);
 
    private const byte ConnectsDown = (1 << (byte)TileConnection.UpDown)
                                      | (1 << (byte)TileConnection.DownLeft)
                                      | (1 << (byte)TileConnection.DownRight);
 
    private const byte ConnectsLeft = (1 << (byte)TileConnection.LeftRight)
                                      | (1 << (byte)TileConnection.UpLeft)
                                      | (1 << (byte)TileConnection.DownLeft);
 
    private const byte ConnectsRight = (1 << (byte)TileConnection.LeftRight)
                                       | (1 << (byte)TileConnection.UpRight)
                                       | (1 << (byte)TileConnection.DownRight);
 
    public readonly Tile1[,] _tiles;
    private readonly Stack<TileOperation> _history = new();
 
    public TileGrid(string[] input)
    {
        _tiles = new Tile1[input[0].Length, input.Length];
        for (int y = 0; y < input.Length; y++)
        {
            for (int x = 0; x < input[y].Length; x++)
            {
                _tiles[x, y] = ParseTile(input[y][x]);
            }
        }
 
        int width = _tiles.GetLength(0);
        int height = _tiles.GetLength(1);
        var edgeOps = new List<ReduceTileOperation>();
 
        for (int x = 0; x < width; x++)
        {
            edgeOps.AddRange(ReduceNeighbors(_tiles, x, -1, 0));
            edgeOps.AddRange(ReduceNeighbors(_tiles, x, height, 0));
        }
 
        for (int y = 0; y < height; y++)
        {
            edgeOps.AddRange(ReduceNeighbors(_tiles, -1, y, 0));
            edgeOps.AddRange(ReduceNeighbors(_tiles, width, y, 0));
        }
 
        foreach (var op in edgeOps)
        {
            op.Apply(_tiles);
        }
    }
 
    public void ReduceAndDeduce()
    {
        while (true)
        {
            Apply(ReduceTiles(_tiles).Select(x => new TileOperation(x)));
 
            var deduceOp = DeduceOneTile(_tiles);
            if (deduceOp is null)
            {
                return;
            }
 
            Apply(deduceOp.Value);
        }
    }
 
    public void GuessRemaining()
    {
        var unknown = FindFirstUnknown();
        while (unknown is not null)
        {
            var (x, y, mask) = unknown.Value;
            Guess(x, y, mask);
 
            while (true)
            {
                ReduceAndDeduce();
                if (IsValid())
                {
                    break;
                }
 
                PickAnotherGuess();
            }
 
            unknown = FindFirstUnknown();
        }
    }
    
    public ulong GetPrintTime()
    {
        ulong printTime = 0;
        for (int y = 0; y < _tiles.GetLength(1); y++)
        {
            for (int x = 0; x < _tiles.GetLength(0); x++)
            {
                if (_tiles[x, y] is not KnownTile k)
                {
                    continue;
                }

                ulong tileFactor = k.Connection switch
                {
                    TileConnection.UpDown => 2,
                    TileConnection.LeftRight => 3,
                    TileConnection.DownRight => 5,
                    TileConnection.DownLeft => 7,
                    TileConnection.UpRight => 11,
                    TileConnection.UpLeft => 13,
                    _ => throw new ArgumentOutOfRangeException()
                };

                printTime += (ulong)(1 + y + 1000 * x) * tileFactor;
            }
        }

        return printTime;
    }
 
    private void Guess(int x, int y, byte mask)
    {
        Apply(new TileOperation(new GuessTileOperation
        {
            X = x,
            Y = y,
            OldConnections = mask,
            Connection = (TileConnection)BitOperations.TrailingZeroCount(mask)
        }));
    }
 
    private void PickAnotherGuess()
    {
        while (true)
        {
            if (!UndoToLastGuess(out var last))
            {
                throw new InvalidOperationException("No solution");
            }
 
            Apply(new TileOperation(new ReduceTileOperation
            {
                X = last.X,
                Y = last.Y,
                Removed = (byte)(1 << (byte)last.Connection)
            }));
 
            if (_tiles[last.X, last.Y] is UnknownTile u && u.PossibleConnections != 0)
            {
                Guess(last.X, last.Y, u.PossibleConnections);
                return;
            }
        }
    }
 
    private bool UndoToLastGuess(out GuessTileOperation guess)
    {
        while (_history.Count > 0)
        {
            var op = _history.Pop();
            Undo(_tiles, op);
            if (op is GuessTileOperation g)
            {
                guess = g;
                return true;
            }
        }
 
        guess = default;
        return false;
    }
 
    private (int X, int Y, byte Mask)? FindFirstUnknown()
    {
        for (int y = 0; y < _tiles.GetLength(1); y++)
        {
            for (int x = 0; x < _tiles.GetLength(0); x++)
            {
                if (_tiles[x, y] is UnknownTile u)
                {
                    return (x, y, u.PossibleConnections);
                }
            }
        }
 
        return null;
    }
 
    private bool IsValid()
    {
        foreach (var tile in _tiles)
        {
            if (tile is UnknownTile{ PossibleConnections: 0 })
            {
                return false;
            }
        }

        return IsSingleLoop();
    }
 
    private bool IsSingleLoop()
    {
        int width = _tiles.GetLength(0);
        int height = _tiles.GetLength(1);

        int traces = 0;
        foreach (var tile in _tiles)
        {
            if (tile is not ObstacleTile)
            {
                traces++;
            }
        }

        var visited = new bool[width, height];
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                if (visited[x, y] || _tiles[x, y] is not KnownTile start)
                {
                    continue;
                }

                visited[x, y] = true;
                var startDirections = Directions(start.Connection);

                for (int pass = 0; pass < 2; pass++)
                {
                    var direction = (Direction)(pass == 0
                        ? BitOperations.TrailingZeroCount(startDirections)
                        : BitOperations.Log2(startDirections));
                    int cx = x;
                    int cy = y;
                    int length = 1;

                    while (true)    
                    {
                        (cx, cy) = Step(cx, cy, direction);
                        if (cx == x && cy == y)
                        {
                            return length == traces;
                        }

                        if (_tiles[cx, cy] is not KnownTile next)
                        {
                            break;
                        }

                        visited[cx, cy] = true;
                        length++;
                        direction = (Direction)BitOperations.TrailingZeroCount(
                            (byte)(Directions(next.Connection) & ~(1 << (byte)Opposite(direction))));
                    }
                }
            }
        }

        return true;
    }
 
    private static (int X, int Y) Step(int x, int y, Direction direction)
    {
        return direction switch
        {
            Direction.Up => (x, y - 1),
            Direction.Down => (x, y + 1),
            Direction.Left => (x - 1, y),
            Direction.Right => (x + 1, y),
            _ => throw new ArgumentOutOfRangeException()
        };
    }
 
    private static Direction Opposite(Direction direction)
    {
        return direction switch
        {
            Direction.Up => Direction.Down,
            Direction.Down => Direction.Up,
            Direction.Left => Direction.Right,
            Direction.Right => Direction.Left,
            _ => throw new ArgumentOutOfRangeException()
        };
    }
 
    private static byte Directions(TileConnection connection)
    {
        return connection switch
        {
            TileConnection.LeftRight => (1 << (byte)Direction.Left) | (1 << (byte)Direction.Right),
            TileConnection.UpDown => (1 << (byte)Direction.Up) | (1 << (byte)Direction.Down),
            TileConnection.UpLeft => (1 << (byte)Direction.Up) | (1 << (byte)Direction.Left),
            TileConnection.UpRight => (1 << (byte)Direction.Up) | (1 << (byte)Direction.Right),
            TileConnection.DownLeft => (1 << (byte)Direction.Down) | (1 << (byte)Direction.Left),
            TileConnection.DownRight => (1 << (byte)Direction.Down) | (1 << (byte)Direction.Right),
            _ => throw new ArgumentOutOfRangeException()
        };
    }
 
    private void Apply(IEnumerable<TileOperation> operations)
    {
        foreach (var op in operations)
        {
            Apply(op);
        }
    }
 
    private void Apply(TileOperation operation)
    {
        Apply(_tiles, operation);
        _history.Push(operation);
    }
 
    private static void Apply(Tile1[,] tiles, TileOperation operation)
    {
        switch (operation)
        {
            case ReduceTileOperation r:
                r.Apply(tiles);
                break;
            case DeduceTileOperation d:
                d.Apply(tiles);
                break;
            case GuessTileOperation g:
                g.Apply(tiles);
                break;
        }
    }
 
    private static void Undo(Tile1[,] tiles, TileOperation operation)
    {
        switch (operation)
        {
            case ReduceTileOperation r:
                r.Undo(tiles);
                break;
            case DeduceTileOperation d:
                d.Undo(tiles);
                break;
            case GuessTileOperation g:
                g.Undo(tiles);
                break;
        }
    }
 
    private static DeduceTileOperation? DeduceOneTile(Tile1[,] tiles)
    {
        for (int y = 0; y < tiles.GetLength(1); y++)
        {
            for (int x = 0; x < tiles.GetLength(0); x++)
            {
                if (tiles[x, y] is not UnknownTile u || BitOperations.PopCount(u.PossibleConnections) != 1)
                {
                    continue;
                }
 
                return new DeduceTileOperation
                {
                    X = x,
                    Y = y,
                    OldConnections = u.PossibleConnections,
                    Connection = (TileConnection)BitOperations.TrailingZeroCount(u.PossibleConnections)
                };
            }
        }
 
        return null;
    }
 
    private static List<ReduceTileOperation> ReduceTiles(Tile1[,] tiles)
    {
        var operations = new List<ReduceTileOperation>();
        for (int y = 0; y < tiles.GetLength(1); y++)
        {
            for (int x = 0; x < tiles.GetLength(0); x++)
            {
                byte? directions = tiles[x, y] switch
                {
                    ObstacleTile => 0,
                    KnownTile k => Directions(k.Connection),
                    UnknownTile => null,
                    _ => throw new ArgumentOutOfRangeException()
                };
 
                if (directions is not null)
                {
                    operations.AddRange(ReduceNeighbors(tiles, x, y, directions.Value));
                }
            }
        }
 
        return operations;
    }
 
    private static List<ReduceTileOperation> ReduceNeighbors(Tile1[,] tiles, int x, int y, byte directions)
    {
        var rUp = (directions & (1 << (byte)Direction.Up)) != 0;
        var rDown = (directions & (1 << (byte)Direction.Down)) != 0;
        var rLeft = (directions & (1 << (byte)Direction.Left)) != 0;
        var rRight = (directions & (1 << (byte)Direction.Right)) != 0;
 
        var operations = new List<ReduceTileOperation>();
 
        AddReduction(operations, tiles, x, y - 1, rUp ? ConnectsDown : (byte)(AllShapes & ~ConnectsDown));
        AddReduction(operations, tiles, x, y + 1, rDown ? ConnectsUp : (byte)(AllShapes & ~ConnectsUp));
        AddReduction(operations, tiles, x - 1, y, rLeft ? ConnectsRight : (byte)(AllShapes & ~ConnectsRight));
        AddReduction(operations, tiles, x + 1, y, rRight ? ConnectsLeft : (byte)(AllShapes & ~ConnectsLeft));
 
        return operations;
    }
 
    private static void AddReduction(List<ReduceTileOperation> operations, Tile1[,] tiles, int x, int y, byte keep)
    {
        if (x < 0 || y < 0 || x >= tiles.GetLength(0) || y >= tiles.GetLength(1)
            || tiles[x, y] is not UnknownTile u)
        {
            return;
        }
 
        var removed = (byte)(u.PossibleConnections & ~keep);
        if (removed == 0)
        {
            return;
        }
 
        operations.Add(new ReduceTileOperation { X = x, Y = y, Removed = removed });
    }
 
    public override string ToString()
    {
        var result = new StringBuilder();
        for (int y = 0; y < _tiles.GetLength(1); y++)
        {
            for (int x = 0; x < _tiles.GetLength(0); x++)
            {
                result.Append(_tiles[x, y] switch
                {
                    ObstacleTile o => o.ToString(),
                    UnknownTile u => u.ToString(),
                    KnownTile k => k.ToString(),
                    _ => throw new ArgumentOutOfRangeException()
                });
            }
 
            result.Append('\n');
        }
 
        return result.ToString();
    }
 
    private static Tile1 ParseTile(char c)
    {
        if (ObstacleTile.TryParse(c, out var obstacle))
        {
            return new Tile1(obstacle.Value);
        }
 
        if (UnknownTile.TryParse(c, out var unknown))
        {
            return new Tile1(unknown.Value);
        }
 
        if (KnownTile.TryParse(c, out var known))
        {
            return new Tile1(known.Value);
        }
 
        throw new ArgumentException("Unknown tile");
    }
}

public static class Dec9
{
    public static async Task SolveAsync(HttpClient httpClient)
    {
        var input = (await httpClient
            .GetStringAsync("https://adventofcode.com/2026/day/9/input"))
            .Trim()
            .Split('\n');

        var grid = new TileGrid(input);
        
        grid.ReduceAndDeduce();
        Console.WriteLine(grid);
        
        grid.GuessRemaining();
        Console.WriteLine(grid);

        Console.WriteLine(grid.GetPrintTime());
    }
}