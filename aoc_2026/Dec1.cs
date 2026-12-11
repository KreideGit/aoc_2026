namespace aoc_2026;

public static class Dec1
{
    public static async Task SolveAsync(HttpClient httpClient)
    {
        var inputs = (await httpClient
            .GetStringAsync("https://adventofcode.com/2026/day/1/input"))
            .TrimEnd()
            .Split('\n')
            .Select(int.Parse)
            .ToArray();

        Dictionary<int, int> occurrences = new();
        foreach(var n in inputs)
        {
            if (!occurrences.TryAdd(n, 1))
            {
                occurrences[n]++;
            }
        }

        var top3 = occurrences
            .OrderByDescending(n => n.Value)
            .Take(3)
            .ToArray();
        
        var least3 = occurrences
            .OrderBy(n => n.Value)
            .Take(3)
            .ToArray();
        
        Console.WriteLine(top3[0].Key * top3[1].Key * top3[2].Key);
        Console.WriteLine(least3[0].Key * least3[1].Key * least3[2].Key);
    }
}