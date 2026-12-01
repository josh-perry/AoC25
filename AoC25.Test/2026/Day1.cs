namespace AoC25.Test._2026;

public class Day1
{
    [Fact]
    public void should_give_expected_result_for_mini_input_part1()
    {
        // Arrange
        var input = """
                    57
                    57
                    55
                    57
                    76
                    78
                    57
                    45
                    43
                    78
                    43
                    76
                    43
                    78
                    57
                    45
                    57
                    76
                    43
                    43
                    76
                    """;

        // Act
        var day = new AoC._2026.Days.Day1();

        // Assert
        Assert.Equal("186276", day.Part1(input));
    }
    
    [Fact]
    public void should_give_expected_result_for_mini_input_part2()
    {
        // Arrange
        var input = """
                    57
                    57
                    55
                    57
                    76
                    78
                    57
                    45
                    43
                    78
                    43
                    76
                    43
                    78
                    57
                    45
                    57
                    76
                    43
                    43
                    76
                    """;

        // Act
        var day = new AoC._2026.Days.Day1();

        // Assert
        Assert.Equal("193050", day.Part2(input));
    }
}