using System.Numerics;
using MathNet.Numerics.LinearAlgebra;

namespace aoc_2026;

public struct AtLine
{
    // Name is at Location
    public string Name;
    public Vector2 Location;

    public static AtLine? TryParse(string str)
    {
        if (!str.Contains("is at"))
        {
            return null;
        }
            
        var s = str.Split("is at").Select(x => x.Trim()).ToArray();
        var v = s[1].Split(',').Select(int.Parse).ToArray();

        return new AtLine()
        {
            Name = s[0],
            Location = new Vector2(v[0], v[1])
        };
    }
}

public struct FromLine
{
    // Name is Offset from OtherName
    public string Name;
    public Vector2 Offset;
    public string OtherName;

    public static FromLine? TryParse(string str)
    {
        var s = str.Split("is").Select(x => x.Trim()).ToArray();
        var f = s[1].Split("from").Select(x => x.Trim()).ToArray();
        var v = f[0].Split(',').Select(int.Parse).ToArray();

        return new FromLine()
        {
            Name = s[0],
            Offset = new Vector2(v[0], v[1]),
            OtherName = f[1],
        };
    }
}

public struct BetweenLine
{
    // Name is between OtherNameA and OtherNameB
    public string Name;
    public string OtherNameA;
    public string OtherNameB;

    public static BetweenLine? TryParse(string str)
    {
        if (!str.Contains("is between"))
        {
            return null;
        }
            
        var s = str.Split("is between").Select(x => x.Trim()).ToArray();
        var a = s[1].Split("and").Select(x => x.Trim()).ToArray();
            
        return new BetweenLine
        {
            Name = s[0], 
            OtherNameA = a[0], 
            OtherNameB = a[1]
        };
    }
}

public union Line(AtLine, FromLine, BetweenLine);

public static class Dec7
{
    public static Line ParseLine(string str)
    {
        var isAt = AtLine.TryParse(str);
        if (isAt is not null)
        {
            return isAt.Value;
        }
        
        var isBetween = BetweenLine.TryParse(str);
        if (isBetween is not null)
        {
            return isBetween.Value;
        }
        
        var from = FromLine.TryParse(str);
        if (from is not null)
        {
            return from.Value;
        }
        
        throw new Exception($"Could not parse line {str}");
    }

    public static Dictionary<string, int> BuildNameIndex(Line[] lines)
    {
        Dictionary<string, int> indices = new();
        foreach (var line in lines)
        {
            string[] names = line switch
            {
                AtLine a => [a.Name],
                BetweenLine b => [b.Name, b.OtherNameA, b.OtherNameB],
                FromLine f => [f.Name, f.OtherName],
            };

            foreach (var name in names)
            {
                if (!indices.ContainsKey(name))
                {
                    indices[name] = indices.Count;
                } 
            }
        }
        return indices;
    }

    public static Vector2 SolveFor(Line[] lines, string target)
    {
        // The input is a system of linear equations
        //
        // A is at 100,200 translates to
        // x0 = (100, 200)
        //
        // A is 100,200 from B translates to
        // x0 - x1 = (100,200)
        //
        // A is between B and C translates to
        // 2*x0 - x1 - x2 = 0
        
        // Assign a x-index to each identifier in lines
        Dictionary<string, int> indices = BuildNameIndex(lines);
        
        // Left hand side x0, x1, x2, ...
        // Right hand side v0, v1, v2, ... (2d vectors)
        var left = Matrix<double>.Build.Dense(lines.Length, indices.Count);
        var right = Matrix<double>.Build.Dense(lines.Length, 2);

        for(int i = 0; i < lines.Length; i++)
        {
            if (lines[i].Value is AtLine a)
            {
                left[i, indices[a.Name]] = 1;
                right[i, 0] = a.Location.X;
                right[i, 1] = a.Location.Y;
            }
            else if (lines[i].Value is BetweenLine b)
            {
                left[i, indices[b.Name]] = 2;
                left[i, indices[b.OtherNameA]] = -1;
                left[i, indices[b.OtherNameB]] = -1;
            }
            else if (lines[i].Value is FromLine f)
            {
                left[i, indices[f.Name]] = 1;
                left[i, indices[f.OtherName]] = -1;
                right[i, 0] = f.Offset.X;
                right[i, 1] = f.Offset.Y;
            }
        }

        var x = left.Svd().SolveAsync(right);
        
        var t = indices[target];
        return new Vector2(
            (float)x[t, 0], 
            (float)x[t, 1]
        );
    }
    
    public static async Task SolveAsync(HttpClient httpClient)
    {
        var lines = (await httpClient
            .GetStringAsync("https://adventofcode.com/2026/day/7/input"))
            .Trim()
            .Split('\n')
            .Select(ParseLine)
            .ToArray();

        Console.WriteLine(SolveFor(lines, "SHOVEL"));
        Console.WriteLine(SolveFor(lines, "X"));
    }
}