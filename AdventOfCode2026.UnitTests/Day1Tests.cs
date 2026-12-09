using Xunit.Abstractions;

namespace AdventOfCode2026.UnitTests;

public class Day1Tests(ITestOutputHelper testOutputHelper)
{
    [Theory]
    [InlineData(new[] { 1, 1, 1 }, new[] { 1 })]
    [InlineData(new[] { 1, 2 }, new[] { 1, 2 })]
    [InlineData(new[] { 1, 2, 3 }, new[] { 1, 2, 3 })]
    [InlineData(new[] { 1, 1, 2 }, new[] { 1, 2 })]
    [InlineData(new[] { 2, 1, 1 }, new[] { 1, 2 })]
    [InlineData(new[] { 2, 2, 1, 1 }, new[] { 2, 1 })]
    [InlineData(new[] { 2, 2, 1, 1, 3 }, new[] { 2, 1, 3 })]
    [InlineData(new[] { 2, 2, 1, 1, 1, 3 }, new[] { 1, 2, 3 })]
    public void GetThreeMostCommonNumbersTest_WhenDifferent3Numbers_ShouldReturnAllTheseNumbers(int[] arr,
        int[] expectedArr)
    {
        var day1 = new Day1();

        var actual = day1.GetOrderByMostCommonNumbers(arr);

        Assert.Equal(expectedArr, actual);
    }

    [Fact]
    public void GetThreeMostCommonNumbersMultipliedResult_WithTestData_ShouldReturnExpectedResult()
    {
        var arr = new[] { 57, 57, 55, 57, 76, 78, 57, 45, 43, 78, 43, 76, 43, 78, 57, 45, 57, 76, 43, 43, 76 };
        var da1 = new Day1();

        var actual = da1.GetThreeMostCommonNumbersMultipliedResult(arr);

        Assert.Equal(186276, actual);
    }
    
    [Fact]
    public void GetThreeLeastCommonNumbersMultipliedResult_WithTestData_ShouldReturnExpectedResult()
    {
        var arr = new[] { 57, 57, 55, 57, 76, 78, 57, 45, 43, 78, 43, 76, 43, 78, 57, 45, 57, 76, 43, 43, 76 };
        var da1 = new Day1();

        var actual = da1.GetThreeLeastCommonNumbersMultipliedResult(arr);

        Assert.Equal(193050, actual);
    }

    [Fact]
    public async Task GetThreeMostCommonNumbersMultipliedResult_WithRealData_ShouldReturnExpectedResult()
    {
        var arr = (await File.ReadAllLinesAsync("Day1.txt")).Select(int.Parse).ToArray();
        var da1 = new Day1();

        var actual = da1.GetThreeMostCommonNumbersMultipliedResult(arr);

        testOutputHelper.WriteLine(actual.ToString());
    }
    
    [Fact]
    public async Task GetThreeLeastCommonNumbersMultipliedResult_WithRealData_ShouldReturnExpectedResult()
    {
        var arr = (await File.ReadAllLinesAsync("Day1.txt")).Select(int.Parse).ToArray();
        var da1 = new Day1();

        var actual = da1.GetThreeLeastCommonNumbersMultipliedResult(arr);

        testOutputHelper.WriteLine(actual.ToString());
    }
}