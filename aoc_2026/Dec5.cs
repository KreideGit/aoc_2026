namespace aoc_2026;

using Instruction = Func<int, int>;

public static class Dec5
{
    public static void EvaluateCombinations(
        HashSet<(int, int)> seenValues,
        int currentValue,
        Instruction[] instructions,
        int depth)
    {
        if (!seenValues.Add((currentValue, depth)))
        {
            // This branch has been explored by
            // a different invocation of EvaluateCombinations
            // and does not to be checked
            return;
        }

        if (depth == 0)
        {
            // Out of presses
            return;
        }

        foreach(var i in instructions)
        {
            var nextValue = i(currentValue);
            if (nextValue > 9999)
            {
                nextValue = currentValue;
            }
            
            EvaluateCombinations(
                seenValues, 
                nextValue, 
                instructions, 
                depth < 0 ? depth : depth - 1
            );
        }
    }

    public static async Task SolveAsync(HttpClient httpClient)
    {
        var instructions = (await httpClient
            .GetStringAsync("https://adventofcode.com/2026/day/5/input"))
            .Trim()
            .Split(' ')
            .Select(ParseInstruction)
            .ToArray();

        // Part 1 (3 presses)
        {
            HashSet<(int, int)> seenNumbers = [];
            EvaluateCombinations(seenNumbers, 0, instructions, 3);
            var sum = seenNumbers.Select(v => v.Item1).Distinct().Sum();
            Console.WriteLine(sum);
        }

        // Part 2 (infinite presses)
        {
            HashSet<(int, int)> seenNumbers = [];
            EvaluateCombinations(seenNumbers, 0, instructions, -1);
            var sum = seenNumbers.Select(v => v.Item1).Distinct().Sum();
            Console.WriteLine(sum);
        }
    }
    
    public static Instruction ParseInstruction(string instruction)
    {
        instruction = instruction.Replace("[", "");
        instruction = instruction.Replace("]", "");

        if (instruction == "oct")
        {
            return d => int.Parse(Convert.ToString(d, 8));
        }

        if (instruction == "bksp")
        {
            return d =>
            {
                var s = d.ToString();
                return s.Length == 1 ? 0 : int.Parse(s[..^1]);
            };
        }

        if (instruction.Contains('/'))
        {
            var v = int.Parse(instruction[1..]);
            return d => d / v;
        }

        if (instruction.Contains('*'))
        {
            var v = int.Parse(instruction[1..]);
            return d => d * v;
        }

        if (instruction.Contains("->"))
        {
            var split = instruction.Split("->");
            var (from, to) = (split[0], split[1]);
            return d => int.Parse(d.ToString().Replace(from, to));
        }

        return d =>
        {
            var s = d.ToString();
            return int.Parse(s + instruction);
        };
    }
}