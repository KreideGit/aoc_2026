using System.Security.Cryptography;

namespace aoc_2026;

public static class Dec5
{
    public static int GetDisplayValue(int displayValue, string instruction)
    {
        instruction = instruction.Replace("[", "");
        instruction = instruction.Replace("]", "");

        if (instruction == string.Empty)
        {
            return displayValue;
        } 
        
        if (instruction == "oct")
        {
            return int.Parse(Convert.ToString(displayValue, 8));
        }

        if (instruction == "bksp")
        {
            var s = displayValue.ToString();
            return s.Length == 1 ? 0 : int.Parse(s[..^1]);
        }

        if (instruction.Contains('/'))
        {
            var v = int.Parse(instruction[1..]);
            return displayValue / v;
        }

        if (instruction.Contains('*'))
        {
            var v = int.Parse(instruction[1..]);
            return displayValue * v;
        }

        if (instruction.Contains("->"))
        {
            var s = instruction.Split("->");
            var d = displayValue.ToString();
            return int.Parse(d.Replace(s[0], s[1]));
        }

        {
            var s = displayValue.ToString();
            return int.Parse(s + instruction); 
        }
    }
    
    public static bool IsValidStartingInstruction(string instruction)
    {
        if (instruction.Contains("->"))
        {
            var s = instruction.Split("->");
            var v = int.Parse(s[0][1..]);
            return v == 0;
        }
        
        return !instruction.Contains("oct")
           && !instruction.Contains("bksp")
           && !instruction.Contains('/')
           && !instruction.Contains('*');
    }
    
    public static int Evaluate(Stack<string> instructions)
    {
        int value = 0;
        foreach(var i in instructions.Reverse())
        {
            var newValue = GetDisplayValue(value, i);
            if (newValue <= 9999)
            {
                value = newValue;
            }
        }
        return value;
    }

    public static void EvaluateCombinations(
        HashSet<(int, int)> seenValues,
        int currentValue,
        string[] instructions,
        int depth)
    {
        if (depth == 0)
        {
            return;
        }
        
        if (!seenValues.Add((currentValue, depth)))
        {
            // This branch has been explored by
            // a different invocation of EvaluateCombinations
            // and does not to be checked further
            return;
        }

        foreach(var i in instructions)
        {
            var nextValue = GetDisplayValue(currentValue, i);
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

    public static void EvaluateCombinations(
        HashSet<(int, int)> seenValues,
        string[] startingInstructions,
        string[] instructions,
        int depth)
    {
        foreach (var i in startingInstructions)
        {
            var initialValue = GetDisplayValue(0, i);
            EvaluateCombinations(
                seenValues, 
                initialValue,
                instructions, 
                depth
            );
        }
    }
    
    public static async Task Solve(HttpClient httpClient)
    {
        var instructions = (await httpClient
            .GetStringAsync("https://adventofcode.com/2026/day/5/input"))
            .Trim()
            .Split(' ');

        var startingInstructions = instructions.Where(IsValidStartingInstruction).ToArray();

        {
           HashSet<(int, int)> seenNumbers = [];
           
           EvaluateCombinations(
               seenNumbers, 
               startingInstructions, 
               instructions, 
               3
            );
           
           var sum = seenNumbers.Select(v => v.Item1).Distinct().Sum();
           Console.WriteLine(sum);
        }
        
        {
            HashSet<(int, int)> seenNumbers = [];
           
            EvaluateCombinations(
                seenNumbers, 
                startingInstructions, 
                instructions, 
                -1
            );
           
            var sum = seenNumbers.Select(v => v.Item1).Distinct().Sum();
            Console.WriteLine(sum);
        }
    }
}