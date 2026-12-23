namespace AdventOfCode2026.UnitTests;

public class Day4Tests
{
    [Theory]
    [InlineData("r", 1)]
    [InlineData("rr", 1)]
    [InlineData("rrr", 1)]
    public void Test1(string input, int expected)
    {
        var day4 = new Day4();

        var instructions = day4.Calculate([input]);

        Assert.Equal(expected, instructions);
    }

    [Theory]
    [InlineData("rg", 2)]
    [InlineData("rgrg", 2)]
    [InlineData("rgbrgb", 3)]
    [InlineData("rgbrgbr", 3)]
    [InlineData("rgbrgbrg", 3)]
    public void Test2(string input, int expected)
    {
        var day4 = new Day4();

        var instructions = day4.Calculate([input]);

        Assert.Equal(expected, instructions);
    }

    [Theory]
    [InlineData("?", 1)]
    [InlineData("r?", 1)]
    public void Test3(string input, int expected)
    {
        var day4 = new Day4();

        var instructions = day4.Calculate([input]);

        Assert.Equal(expected, instructions);
    }

    [Fact]
    public void Test4()
    {
        var day4 = new Day4();

        var arr = new[]
        {
            "rgbrgbrgbr",
            "?rv",
            "o??v???y",
            "??bg?v??",
            "??b?????",
            "???"
        };
        var instructions = day4.Calculate(arr);

        Assert.Equal(16, instructions);
    }

    [Fact]
    public void Test5()
    {
        var day4 = new Day4();

        var arr = new[]
        {
            "rro??",
            "?g",
            "?g???",
            "??r?????",
            "??g?",
            "??",
            "yy?v?o",
            "???v",
            "b?g??",
            "?y??v?or",
            "????r?o",
            "??",
            "?????",
            "?r??v?r"
        };
        var instructions = day4.Calculate(arr);

        Assert.Equal(31, instructions);
    }

    [Fact]
    public async Task Real()
    {
        var arr = await File.ReadAllLinesAsync("Day4.txt");

        var day4 = new Day4();

        var instructions = day4.Calculate(arr);

        Assert.Equal(8023, instructions);
    }
    
    // [Fact]
    // public async Task Real2()
    // {
    //     var arr = await File.ReadAllTextAsync("Day4.txt");
    //
    //     var day4 = new Day4();
    //
    //     var replace = arr.Replace(Environment.NewLine, "");
    //     var instructions = day4.Calculate([replace]);
    //
    //     Assert.Equal(16, instructions);
    // }
    
    // [Fact]
    // public void Test6()
    // {
    //     var day4 = new Day4();
    //
    //     var replace =
    //         "rro???g?g?????r???????g???yy?v?o???vb?g???y??v?or????r?o????????r??v?r";
    //     var instructions = day4.Calculate([replace]);
    //
    //     Assert.Equal(16, instructions);
    // }
}