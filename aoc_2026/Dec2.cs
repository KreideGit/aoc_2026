namespace aoc_2026;

public static class Dec2
{
    public static int CalculateDistance(string input)
    {
        var pattern = "roygbv";
        var position = 0;
        var distance = 0;
        
        foreach (var c in input)
        {
            var index = pattern.IndexOf(c);
            if (position >= index)
            {
                distance += pattern.Length - position;
                position = 0;
            }
            
            distance += index - position;
            position = index;
        }

        return distance;
    }
    
    public static async Task SolveAsync(HttpClient httpClient)
    {
        var input = (await httpClient
            .GetStringAsync("https://adventofcode.com/2026/day/2/input"))
            .Trim();
        
        var distance1 = CalculateDistance(input);
        Console.WriteLine(distance1);
        
        var ordered = string.Concat(input.OrderBy("rvbgyo".IndexOf));
        var distance2 = CalculateDistance(ordered);
        Console.WriteLine(distance2);
    }
}