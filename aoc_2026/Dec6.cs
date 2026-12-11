using MathNet.Numerics.LinearAlgebra;

namespace aoc_2026;

public static class Dec6
{
    public static async Task SolveAsync(HttpClient httpClient)
    {
        var input = (await httpClient
            .GetStringAsync("https://adventofcode.com/2026/day/6/input"))
            .Trim()
            .Split('\n');

        var graph = BuildGraph(input);
        var grid = BuildGrid(graph);
        
        // Part 1
        Console.WriteLine(grid[grid.GetLength(0) / 2, grid.GetLength(1) / 2]);
        
        // Part 2
        var id1 = GetIdCoordinates(grid, 1);
        var id2 = GetIdCoordinates(grid, 2);
        var id3 = GetIdCoordinates(grid, 3);

        var id1Target = (47, 30);
        var id2Target = (29, 59);
        var id3Target = (56, 35);
        
        var transform = DetermineTransform(
            id1, id2, id3, 
            id1Target, id2Target, id3Target
        );
        
        var id2026 = GetIdCoordinates(grid, 2026);
        var id2026Target = ApplyTransform(transform, id2026);
        Console.WriteLine(id2026Target);
    }
    
    public static Dictionary<int, HashSet<int>> BuildGraph(string[] input)
    {
        Dictionary<int, HashSet<int>> edges = new();
        foreach (var line in input)
        {
            var split = line.Split('-');

            var first = int.Parse(split[0]);
            if (!edges.ContainsKey(first))
            {
                edges.Add(first, []);
            }

            var second = split[1].Split(',');
            foreach (var s in second)
            {
                var n = int.Parse(s);
                edges[first].Add(n);

                if (!edges.ContainsKey(n))
                {
                    edges.Add(n, []);
                }

                edges[n].Add(first);
            }
        }

        return edges;
    }

    public static int[,] BuildGrid(Dictionary<int, HashSet<int>> graph)
    {
        var size = (int)Math.Sqrt(graph.Count);
        var grid = new int[size, size];

        var corner = graph.First(x => x.Value.Count == 2).Key;
        
        grid[0, 0] = corner;
        grid[0, 1] = graph[corner].First();
        grid[1, 0] = graph[corner].Last();
        for (int k = 2; k < size; k++)
        {
            // x1 x2 x3
            
            // x4 is the element of x2 which has a maximum of 3 connections
            // and is not the element to the left of x2
            grid[0, k] = graph[grid[0, k-1]]
                .First(x => x != grid[0, k-2] && graph[x].Count < 4);
            
            grid[k, 0] = graph[grid[k-1, 0]]
                .First(x => x != grid[k-2, 0] && graph[x].Count < 4);
        }

        for (int r = 1; r < size; r++)
        {
            for (int c = 1; c < size; c++)
            {
                // x1 - x2
                // |    |
                // x3 - x4
                //
                // x4 is the shared element of x2 and x3 which is not x1
                
                grid[r, c] = graph[grid[r, c-1]]
                    .First(x => graph[grid[r-1, c]].Contains(x) && x != grid[r - 1, c - 1]);
            }
        }

        return grid;
    }

    public static (int, int) GetIdCoordinates(int[,] grid, int id)
    {
        for (int i = 0; i < grid.GetLength(0); i++)
        {
            for (int j = 0; j < grid.GetLength(1); j++)
            {
                if (grid[i, j] == id)
                {
                    return (i, j);
                }
            }
        }
        return (-1, -1);
    }
    
    public static Matrix<double> DetermineTransform(
        (int, int) x1, (int, int) x2, (int, int) x3,
        (int, int) y1, (int, int) y2, (int, int) y3)
    {
        // From the coordinates you can see that no scaling
        // is involed so the points need to be translated.
        // The resulting matrix therefore needs to 3x3
        
        var p = Matrix<double>.Build.DenseOfColumnArrays(
            [x1.Item1, x1.Item2, 1], 
            [x2.Item1, x2.Item2, 1], 
            [x3.Item1, x3.Item2, 1]
        );
        
        var q = Matrix<double>.Build.DenseOfColumnArrays(
            [y1.Item1, y1.Item2, 1], 
            [y2.Item1, y2.Item2, 1], 
            [y3.Item1, y3.Item2, 1]
        );

        return q * p.Inverse();
    }
    
    public static (int, int) ApplyTransform(Matrix<double> transform, (int, int) point)
    {
        var result = transform * Vector<double>.Build.Dense([point.Item1, point.Item2, 1]);
        return ((int)Math.Round(result[0]), (int)Math.Round(result[1]));
    }
}