namespace aoc_2026;

public static class Dec8
{
    //  Seed "abcde"
    //  Formula for calculating appended string length (1 + 2 + 3 + 4 + ...):
    //  l(n) = n * (n + 1) / 2
    //  n(l) = (sqrt(8l + 1) - 1) / 2
    
    //  TracePosition(60)
    //  abcde|a|cb|edc|caed|ebcae|cdebca|accdebc|deaccdeb|bedeaccde|acbedeaccd|ceacbedeacc
    //                                                                       ^ 60
    //  60 - seed length = 55
    //  n(55) = 10 (round up, for example 54 also was generated with n = 10)
    //  The 'd' was added at n = 10
    // 
    //  Figure out the index of the d
    //  lengthBeforeStep = l(n - 1) = 45
    //  indexInBlock = 55 - 45 = 10 (last letter)
    // 
    //  n = 10 appended the characters from position 10-19 (in reverse order)
    //  originalPosition = n + (n - indexInBlock) = 2 * n - indexInBlock
    //
    //  TracePosition(originalPosition, seedLength)
    //  If originalPosition lies within seedLength we can return the final index
    public static long TracePosition(long position, long seedLength)
    {
        if (position <= seedLength)
        {
            return position;
        }

        long l = position - seedLength;
        long n = (long)Math.Ceiling((Math.Sqrt(8 * l + 1.0) - 1) / 2);
        
        long lengthBeforeStep = (n -1) * n / 2;
        long indexInBlock = l - lengthBeforeStep;

        return TracePosition(2 * n - indexInBlock, seedLength);
    }
    
    public static string GetPassword(char[] input, long start, int length)
    {
        var password = string.Empty;
        
        for (int i = 0; i < length; i++)
        {
            long pos = TracePosition(start + i, input.Length); 
            password += input[pos - 1];
        }

        return password;
    }
    
    public static async Task SolveAsync(HttpClient httpClient)
    {
       var input = (await httpClient
            .GetStringAsync("https://adventofcode.com/2026/day/8/input"))
            .Trim()
            .Split('\n');

       var seed = input[0].Split("Seed: ")[1].ToCharArray();
       var start = int.Parse(input[1].Split("Password start: ")[1]);
       var length = int.Parse(input[2].Split("Password length: ")[1]);
       
       Console.WriteLine(GetPassword(seed, start, length));
       Console.WriteLine(GetPassword(seed, 100000000000000 + start, length));
    }
}