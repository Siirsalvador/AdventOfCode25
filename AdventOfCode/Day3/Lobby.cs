namespace AdventOfCode.Day3;

public static class Lobby
{
    public static void Run()
    {
        Console.WriteLine($"Day 3 - Lobby - Part 1: {Part1()}"); // ans - 17278
        Console.WriteLine($"Day 3 - Lobby - Part 2: {Part2()}"); // ans - 171528556468625
    }

    private static int Part1()
    {
        var input = GetInput();
        int ans = 0;
        
        foreach (var line in input)
        {
            int lMax = int.MinValue;
            int rMax = int.MinValue;
            int bound = -1;

            for (int i = 0; i < line.Length; i++)
            {
                if (i < line.Length - 1)
                {
                    if(lMax < int.Parse(line[i].ToString()))
                    {
                        lMax = int.Parse(line[i].ToString());
                        bound = i;
                    }
                }
            }
            for (int i = bound + 1; i < line.Length; i++)
            {
                rMax = Math.Max(rMax, int.Parse(line[i].ToString()));
            }
            
            var res = $"{lMax}{rMax}";
            ans += int.Parse(res);
        }

        return ans;
    }
    
    private static long Part2()
    {
        var input = GetInput();
        long ans = 0;
        var stack = new List<int>();

        foreach (var line in input)
        {
            int removeCount = line.Length - 12;
            
            foreach (var item in line)
            {
                int digit = item - '0';
                while(removeCount > 0 && stack.Count > 0 && stack[^1] < digit)
                {
                    stack.RemoveAt(stack.Count - 1);
                    removeCount--;
                }
                stack.Add(digit);
            }

            while (removeCount > 0)
            {
                stack.RemoveAt(stack.Count - 1);
                removeCount--;
            }
            string res = string.Join("", stack.Take(12));
            ans += long.Parse(res);
            stack.Clear();
        }
        
        return ans;
    }
        
    private static string[] GetInput()
    {
        return File.ReadAllLines("Day3/input.txt");
    }
}