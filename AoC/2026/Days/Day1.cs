using AoC.Shared;

namespace AoC._2026.Days;

public class Day1 : IDay
{
    public int Day => 1;

    public int Year => 2026;

    public string Part1(string input)
    {
        var inputs = input.Split(Environment.NewLine).Select(x => int.Parse(x));

        var result = inputs
            .GroupBy(x => x)
            .ToDictionary(group => group.Key, group => group.Count())
            .OrderByDescending(x => x.Value)
            .Take(3)
            .Select(x => x.Key)
            .Aggregate((x, y) => x * y);
        
        return result.ToString();
    }

    public string Part2(string input)
    {
        var inputs = input.Split(Environment.NewLine).Select(x => int.Parse(x));

        var result = inputs
            .GroupBy(x => x)
            .ToDictionary(group => group.Key, group => group.Count())
            .OrderBy(x => x.Value)
            .Take(3)
            .Select(x => x.Key)
            .Aggregate((x, y) => x * y);
        
        return result.ToString();
    }
}