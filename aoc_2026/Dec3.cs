namespace aoc_2026;

public static class Dec3
{
    public static async Task SolveAsync(HttpClient httpClient)
    {
        var input = (await httpClient
            .GetStringAsync("https://adventofcode.com/2026/day/3/input"))
            .Trim()
            .Split('\n');
        
        int squareCount = 0;
        for (int i = 0; i < input.Length; i++)
        {
            for (int j = 0; j < input[i].Length; j++)
            {
                if (input[i][j] != '#')
                {
                    continue;
                }

                var x1 = j;
                var y1 = i;

                for (int k = y1; k < input.Length; k++)
                {
                    for (int l = x1 + 1; l < input[k].Length; l++)
                    {
                        if (input[k][l] != '#')
                        {
                            continue;
                        }

                        var x2 = l;
                        var y2 = k;

                        var dirX = x2 - x1;
                        var dirY = y2 - y1;
                        var x3 = x1 - dirY;
                        var y3 = y1 + dirX;
                    
                        if (x3 >= 0 && y3 < input.Length
                            && input[y3][x3] == '#')
                        {
                            var x4 = x3 + dirX;
                            var y4 = y3 + dirY;
                        
                            if (y4 < input[k].Length
                                && input[y4][x4] == '#')
                            {
                                squareCount++;
                            }
                        }
                    }
                }
            }
        }
        
        Console.WriteLine(squareCount);
    }
}