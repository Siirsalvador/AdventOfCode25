using System.Diagnostics;
using System.Net;

namespace AdventOfCode.Day4;

public static class PrintingDepartment
{
    public static void Run()
    {
        Console.WriteLine($"Day 4 - Printing Department - Part 1: {Part1()}"); // ans - 1489
        Console.WriteLine($"Day 4 - Printing Department - Part 2: {Part2()}"); // ans - 8890
    }

    private static int Part1()
    {
        var input = GetInput();
        var directions = new List<(int x, int y)>(){
            (0, 1), // Up
            (1, 0), // Right
            (0, -1), // Down
            (-1, 0), // Left
            (-1, -1), // Up-Left
            (-1, 1), // Up-Right
            (1, -1), // Down-Left
            (1, 1) // Down-Right
        };

        var res = 0;

        for (int i = 0; i < input.Length; i++)
        {
            for (int j = 0; j < input[i].Length; j++)
            {
                if (input[i][j] == '.')
                {
                    continue;
                }

                if (input[i][j] == '@')
                {
                    int c = 0;
                    foreach (var direction in directions)
                    {
                        var newX = i + direction.x;
                        var newY = j + direction.y;
                        if (newX >= 0 && newX < input.Length && newY >= 0 && newY < input[i].Length)
                        {
                            if (input[newX][newY] == '@')
                                c += 1;
                        }
                    }

                    if (c < 4)
                    {
                        res += 1;
                    }
                }
            }
        }

        return res;
    }
    
    private static int Part2()
    {
        var input = GetInput();
        var directions = new List<(int x, int y)>()
        {
            (0, 1), // Up
            (1, 0), // Right
            (0, -1), // Down
            (-1, 0), // Left
            (-1, -1), // Up-Left
            (-1, 1), // Up-Right
            (1, -1), // Down-Left
            (1, 1) // Down-Right
        };

        int res = 0;
        
        int rows = input.Length;
        int cols = input[0].Length;

        var grid = new char[rows][];
        for(int i = 0; i < rows; i++)
        {
            grid[i] = input[i].ToCharArray();
        }
        
        bool InBounds(int x, int y) => x >= 0 && x < rows && y >= 0 && y < cols;

        int CountNeighbors(int x, int y)
        {
            int c = 0;
            foreach (var direction in directions)
            {
                int nx = x + direction.x, ny = y + direction.y;
                if(InBounds(nx, ny) && grid[nx][ny] == '@')
                {
                    c++;
                }
            }
            return c;
        }
        
        var current = new HashSet<(int x, int y)>();
        for(int i = 0; i < rows; i++)
        {
            for(int j = 0; j < cols; j++)
            {
                if(grid[i][j] == '@')
                {
                    current.Add((i, j));
                }
            }
        }
        
        while(current.Count > 0)
        {
            var next = new HashSet<(int x, int y)>();
            foreach (var (x, y) in current)
            {
                if(grid[x][y] != '@')
                {
                    continue;
                }

                if (CountNeighbors(x, y) < 4)
                {
                    grid[x][y] = '.';
                    res++;

                    foreach (var direction in directions)
                    {
                        int nx = x + direction.x, ny = y + direction.y;
                        if (InBounds(nx, ny) && grid[nx][ny] == '@')
                        {
                            next.Add((nx, ny));
                        }
                    }
                }
            }

            current = next;
        }
        
        return res;
    }
    
    private static string[] GetInput()
    {
        return File.ReadAllLines("Day4/input.txt");
    }
}