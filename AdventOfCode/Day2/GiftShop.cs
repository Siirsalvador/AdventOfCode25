namespace AdventOfCode.Day2;

public static class GiftShop
{
    public static void Run()
    {
        
        Console.WriteLine($"Day 2 - Gift Shop - Part 1: {Part1()}"); // ans - 52316131093
        Console.WriteLine($"Day 2 - Gift Shop - Part 2: {Part2()}"); // ans - 69564213293
    }

    private static long Part1()
    {
        string[] input = GetInput();
        long ans = 0;
        foreach (string range in input)
        {
            string[] splitPair = range.Split('-');
            string first = splitPair[0];
            string second = splitPair[1];

            for(long i = long.Parse(first); i <= long.Parse(second); i++)
            {
                if (!IsValid_1(i.ToString()))
                {
                    ans+= i;
                }
            }
        }
        
        return ans;
    }

    private static long Part2()
    {
        string[] input = GetInput();
        long ans = 0;
        foreach (string range in input)
        {
            string[] splitPair = range.Split('-');
            string first = splitPair[0];
            string second = splitPair[1];

            for(long i = long.Parse(first); i <= long.Parse(second); i++)
            {
                if (!IsValid_2(i.ToString()))
                {
                    ans+= i;
                }
            }
        }
        
        return ans;
    }
    
    private static bool IsValid_1(string input)
    {
        if (input.Length % 2 != 0)
        {
            return true;
        }
 
        bool isValid = false;

        int i = 0;
        while (!isValid && i <= input.Length)
        {
            int j = (input.Length / 2) + i;
            if (j >= input.Length)
                break;
            if (input[i] != input[j])
                isValid = true;
            i++;
        }
        return isValid;
    }
    
    private static bool IsValid_2(string input)
    {
        int inputLength = input.Length;

        for (int lengthOfRepeatingSubstring = 1; lengthOfRepeatingSubstring <= inputLength / 2; lengthOfRepeatingSubstring++)
        {
            if (inputLength % lengthOfRepeatingSubstring != 0)
            {
                continue;
            }

            int index = 0;
            while (index + lengthOfRepeatingSubstring < inputLength && input[index] == input[index + lengthOfRepeatingSubstring])
                index++;
            if (index + lengthOfRepeatingSubstring == inputLength)
            {
                return false;
            }
        }

        return true;
    }
    
    private static string[] GetInput()
    {
        return File.ReadAllText("Day2/input.txt").Split(',');
    }
}