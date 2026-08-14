namespace AdventOfCode.Day1;

public static class SecretEntrance {
    public static void Run()
    {
        var input = SecretEntrance.GetInput();
        const int min = 0;
        const int max = 100;
        int ans = 0;
        int pos = 50;
        
        foreach (var current in input)
        {
            int amount = int.Parse(current.Substring(1)) % max;
            
            switch (current[0])
            {
                case 'R':
                {
                    pos += amount;
                    if (pos >= max)
                    {
                        pos %= max;
                    }
                    break;
                }
                case 'L':
                {
                    pos -= amount;
                    if (pos < min)
                    {
                        int temp = min - pos;
                        pos = max - temp;
                    }

                    break;
                }
            }

            if (pos == 0)
            {
                ans += 1;
            }
        }

        Console.WriteLine($"Day 1 - Secret Entrance: {ans}"); // ans - 1078
    }
    
    private static string[] GetInput()
    {
        return File.ReadAllLines("Day1/input.txt");
    }
}