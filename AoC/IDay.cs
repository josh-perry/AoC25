namespace AoC.Shared;

public interface IDay
{
    int Day { get; }
    
    int Year { get; }
    
    string Part1(string input);

    string Part2(string input);
}
