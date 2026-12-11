namespace AdventOfCode2026.UnitTests;

public class Day2Tests
{
    [Theory]
    [InlineData("o", 1)]
    [InlineData("y", 2)]
    [InlineData("g", 3)]
    [InlineData("b", 4)]
    [InlineData("v", 5)]
    [InlineData("r", 6)]
    public void CalculateDistance_WhenSingleWaypoint_ShouldReturnExpectedDistance(string waypoints, int expectedDistance)
    {
        var day2 = new Day2();

        var actual = day2.CalculateDistance("roygbv", waypoints);
        
        Assert.Equal(expectedDistance, actual);
    }
    
    [Theory]
    [InlineData("oy", 2)]
    [InlineData("gb", 4)]
    [InlineData("roygbv", 11)]
    [InlineData("vv", 11)]
    [InlineData("vbgyor", 30)]
    [InlineData("vvvvvv", 35)]
    public void CalculateDistance_WhenMultipleWaypoints_ShouldReturnExpectedDistance(string waypoints, int expectedDistance)
    {
        var day2 = new Day2();

        var actual = day2.CalculateDistance("roygbv", waypoints);
        
        Assert.Equal(expectedDistance, actual);
    }
    
    [Fact]
    public async Task CalculateDistance_WithRealData_ShouldReturnExpectedDistance()
    {
        var program = await File.ReadAllTextAsync("Day2.txt");
        var day2 = new Day2();

        var actual = day2.CalculateDistance("roygbv", program.TrimEnd());
        
        Assert.Equal(3756, actual);
    }
    
    [Theory]
    [InlineData("rybryb", 16)]
    [InlineData("rrbbyy", 32)]
    [InlineData("groovyyoyo", 37)]
    [InlineData("rvgyyyoooo", 55)]
    public void CalculateDistance_Test(string waypoints, int expectedDistance)
    {
        var day2 = new Day2();

        var actual = day2.CalculateDistance("roygbv",waypoints);
        
        Assert.Equal(expectedDistance, actual);
    }
    
    [Theory]
    [InlineData("rybryb", 32)]
    [InlineData("rrbbyy", 32)]
    [InlineData("groovyyoyo", 55)]
    [InlineData("rvgyyyoooo", 55)]
    public void CalculateRearrangedInstructionsDistance_WithTestData_ShouldCalculateOnSortedProgram(string waypoints, int expectedDistance)
    {
        var day2 = new Day2();

        var actual = day2.CalculateRearrangedInstructionsDistance("roygbv",waypoints);
        
        Assert.Equal(expectedDistance, actual);
    }
    
    [Fact]
    public async Task CalculateRearrangedInstructionsDistance_WithRealData_ShouldReturnExpectedDistance()
    {
        var program = await File.ReadAllTextAsync("Day2.txt");
        var day2 = new Day2();

        var actual = day2.CalculateRearrangedInstructionsDistance("roygbv", program.TrimEnd());
        
        Assert.Equal(6247, actual);
    }
}