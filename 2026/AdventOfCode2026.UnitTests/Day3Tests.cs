namespace AdventOfCode2026.UnitTests;

public class Day3Tests
{
    [Fact]
    public void CalculateSquares_WithoutRotation_WhenTreesOnlyInCorners_ShouldReturnOne()
    {
        const string map = """
                           #...#
                           .....
                           .....
                           .....
                           #...#
                           """;

        var day3 = new Day3();

        int squares = day3.CalculateSquares(map, false);
        
        Assert.Equal(1, squares);
    }
    [Fact]
    public void CalculateSquares_WithoutRotation_WhenExtraTreesAroundSquare_ShouldReturnOne()
    {
        const string map = """
                           #....
                           .##.#
                           .....
                           .....
                           .#..#
                           """;

        var day3 = new Day3();

        int squares = day3.CalculateSquares(map, false);
        
        Assert.Equal(1, squares);
    }
    
    [Fact]
    public void CalculateSquares_WithoutRotation_WhenSquareSmallerThanMap_ShouldReturnOne()
    {
        const string map = """
                           .#..#
                           .....
                           .....
                           .#..#
                           .....
                           """;

        var day3 = new Day3();

        int squares = day3.CalculateSquares(map, false);
        
        Assert.Equal(1, squares);
    }
    
    [Fact]
    public void CalculateSquares_WithoutRotation_WhenMapFullOfTrees_ShouldCountAllSquares()
    {
        const string map = """
                           #####
                           #####
                           #####
                           #####
                           #####
                           """;

        var day3 = new Day3();

        int squares = day3.CalculateSquares(map, false);
        
        Assert.Equal(30, squares);
    }
    
    [Fact]
    public void CalculateSquares_WithoutRotation_WhenSquaresOverlap_ShouldCountEachSquare()
    {
        const string map = """
                           #...#..
                           .......
                           ..#...#
                           .......
                           #...#..
                           .......
                           ..#...#
                           """;

        var day3 = new Day3();

        int squares = day3.CalculateSquares(map, false);
        
        Assert.Equal(2, squares);
    }
    
    [Fact]
    public void CalculateSquares_WithoutRotation_WhenSquaresShareTrees_ShouldCountEachSquare()
    {
        const string map = """
                           #.#.#
                           .....
                           #.#.#
                           .....
                           #.#.#
                           """;

        var day3 = new Day3();

        int squares = day3.CalculateSquares(map, false);
        
        Assert.Equal(5, squares);
    }
    
    [Fact]
    public async Task CalculateSquares_WithoutRotation_WithRealData_ShouldReturnExpectedSquares()
    {
        var map = await File.ReadAllTextAsync("Day3.txt");

        var day3 = new Day3();

        int squares = day3.CalculateSquares(map.TrimEnd(), false);
        
        Assert.Equal(331, squares);
    }
    
    [Fact]
    public async Task CalculateSquares_WithRotation_WithRealData_ShouldReturnExpectedSquares()
    {
        var map = await File.ReadAllTextAsync("Day3.txt");

        var day3 = new Day3();

        int squares = day3.CalculateSquares(map.TrimEnd());
        
        Assert.Equal(1369, squares);
    }
    
    [Fact]
    public void CalculateSquares_WithRotation_WhenSquareIsRotated_ShouldReturnOne()
    {
        const string map = """
                           .#...
                           ....#
                           .....
                           #....
                           ...#.
                           """;

        var day3 = new Day3();

        int squares = day3.CalculateSquares(map);
        
        Assert.Equal(1, squares);
    }
    
    [Fact]
    public void CalculateSquares_WithRotation_WhenMapFullOfTrees_ShouldCountAllSquares()
    {
        const string map = """
                           #######
                           #######
                           #######
                           #######
                           #######
                           #######
                           #######
                           """;

        var day3 = new Day3();

        int squares = day3.CalculateSquares(map);
        
        Assert.Equal(196, squares);
    }
}