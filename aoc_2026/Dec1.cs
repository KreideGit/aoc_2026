namespace aoc_2026;

public static class dec_1
{
    public static async Task Solve()
    {
        var input = (await new HttpClient()
            .GetStringAsync("https://adventofcode.com/2026/day/1/input"))
            .Split('\n')
            .Select(Int32.Parse)
            .ToString();

        
    }
}