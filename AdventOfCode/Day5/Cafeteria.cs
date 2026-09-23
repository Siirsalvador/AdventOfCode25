using AdventOfCode.Day4;

namespace AdventOfCode.Day5;

public static class Cafeteria
{
    public static void Run()
    {
        Console.WriteLine($"Day 5 - Cafeteria - Part 1: {Part1()}"); // ans - 733
        Console.WriteLine($"Day 5 - Cafeteria - Part 2: {Part2()}"); // ans - 345821388687084
    }

    private static int Part1()
    {
        var input = GetInput();

        var rawRanges = input.Where(line => line.Contains('-')).Select(line =>
        {
            var splitRange = line.Split('-');
            return new IntRange(long.Parse(splitRange[0]), long.Parse(splitRange[1]));
        }).ToList();
        var ingredients = input.Where(line => !line.Contains('-') && !string.IsNullOrWhiteSpace(line)).ToList();

        // int result = 0;
        
        // foreach (var ingredient in ingredients)
        // {
        //     foreach (var range in ranges)
        //     {
        //         var splitRange = range.Split('-');
        //         var curRange = new IntRange(long.Parse(splitRange[0]), long.Parse(splitRange[1]));
        //         if(curRange.Contains(long.Parse(ingredient)))
        //         {
        //             result++;
        //             break;
        //         }
        //     }
        // }
        //
        // return result;
        
        var ranges = MergeRanges(rawRanges);
        return ingredients.Count(n => ranges.Any(r => r.Contains(long.Parse(n))));
    }
    
    private static long Part2()
    {
        var input = GetInput();

        var rawRanges = input.Where(line => line.Contains('-')).Select(line =>
        {
            var splitRange = line.Split('-');
            return new IntRange(long.Parse(splitRange[0]), long.Parse(splitRange[1]));
        }).ToList();
        var ingredients = input.Where(line => !line.Contains('-') && !string.IsNullOrWhiteSpace(line)).ToList();
        var ranges = MergeRanges(rawRanges);

        return ranges.Sum(r => r.Length);
    }
    
    private static string[] GetInput()
    {
        return File.ReadAllLines("Day5/input.txt");
    }

    private readonly record struct IntRange(long Start, long End)
    {
        public bool Contains(long value) => value >= Start && value <= End;

        public long Length => End - Start + 1;
    }
    
    static List<IntRange> MergeRanges(IEnumerable<IntRange> ranges)
    {
        var merged = new List<IntRange>();

        foreach (var range in ranges.OrderBy(r => r.Start))
        {
            if (merged.Count > 0 && range.Start <= merged[^1].End)
            {
                var last = merged[^1];
                merged[^1] = last with { End = Math.Max(last.End, range.End) };
            }
            else
            {
                merged.Add(range);
            }
        }
        return merged;
    }
}