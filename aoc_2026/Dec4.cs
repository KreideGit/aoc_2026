namespace aoc_2026;

public static class Dec4
{
    public static int CalculcateInstructions(string input)
    {
        for (int j = 1; j <= input.Length; j++)
        {
            var str = input.Substring(0, j).ToCharArray();
            bool match = true;
            for (int k = 0; k < input.Length; k++)
            {
                var index = k % str.Length;
                if (str[index] == '?')
                {
                    str[index] = input[k];
                }   
                
                if (input[k] != '?' && str[index] != input[k])
                {
                    match = false;
                    break;
                }
            }

            if (match)
            {
                return j;
            }
        }
        
        throw new ArgumentException("Input is not a valid input.");
    }
    
    public static async Task SolveAsync(HttpClient httpClient)
    {
       var input = (await httpClient
            .GetStringAsync("https://adventofcode.com/2026/day/4/input"))
            .Trim()
            .Split('\n');
       
        int totalInstructions = 0;
        for (int i = 0; i < input.Length; i++)
        {
            totalInstructions += CalculcateInstructions(input[i]);
        }
        Console.WriteLine(totalInstructions);
        
        var joinedInput = string.Join("", input);
        int instructions = CalculcateInstructions(joinedInput);
        Console.WriteLine(instructions);
    }
}