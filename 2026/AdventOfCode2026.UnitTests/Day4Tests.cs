namespace AdventOfCode2026.UnitTests;

public class Day4Tests
{
    [Theory]
    [InlineData("r", 1)]
    [InlineData("rr", 1)]
    [InlineData("rrr", 1)]
    public void CalculateTotalRequiredInstructions_WhenSingleColorRepeats_ShouldReturnOne(string barcode, int expected)
    {
        var actual = Day4.CalculateTotalRequiredInstructions([barcode]);

        Assert.Equal(expected, actual);
    }

    [Theory]
    [InlineData("rg", 2)]
    [InlineData("rgrg", 2)]
    [InlineData("rgbrgb", 3)]
    [InlineData("rgbrgbr", 3)]
    [InlineData("rgbrgbrg", 3)]
    public void CalculateTotalRequiredInstructions_WhenMultipleColorsRepeat_ShouldReturnRepeatingSequenceLength(string barcode, int expected)
    {
        var actual = Day4.CalculateTotalRequiredInstructions([barcode]);

        Assert.Equal(expected, actual);
    }

    [Theory]
    [InlineData("?", 1)]
    [InlineData("r?", 1)]
    public void CalculateTotalRequiredInstructions_WhenBarcodeHasIllegibleColors_ShouldReturnFewestInstructions(string barcode, int expected)
    {
        var actual = Day4.CalculateTotalRequiredInstructions([barcode]);

        Assert.Equal(expected, actual);
    }

    [Fact]
    public void CalculateTotalRequiredInstructions_WithMultipleBarcodes_ShouldReturnSumOfAllBarcodes()
    {
        var barcodes = new[]
        {
            "rgbrgbrgbr",
            "?rv",
            "o??v???y",
            "??bg?v??",
            "??b?????",
            "???"
        };
        var actual = Day4.CalculateTotalRequiredInstructions(barcodes);

        Assert.Equal(16, actual);
    }

    [Fact]
    public void CalculateTotalRequiredInstructions_WithTestData_ShouldReturnExpectedResult()
    {
        var barcodes = new[]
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
        var actual = Day4.CalculateTotalRequiredInstructions(barcodes);

        Assert.Equal(31, actual);
    }

    [Fact]
    public async Task CalculateTotalRequiredInstructions_WithRealData_ShouldReturnExpectedResult()
    {
        var barcodes = await File.ReadAllLinesAsync("Day4.txt");

        var actual = Day4.CalculateTotalRequiredInstructions(barcodes);

        Assert.Equal(8023, actual);
    }

    [Fact]
    public async Task CalculateFewestInstructions_WithRealDataJoinedIntoSingleBarcode_ShouldReturnExpectedResult()
    {
        var fileContent = await File.ReadAllTextAsync("Day4.txt");

        var barcode = fileContent.Replace(Environment.NewLine, "");
        var actual = Day4.CalculateFewestInstructions(barcode);

        Assert.Equal(1524, actual);
    }

    [Fact]
    public void CalculateFewestInstructions_WithTestDataJoinedIntoSingleBarcode_ShouldReturnExpectedResult()
    {
        var barcode =
            "rro???g?g?????r???????g???yy?v?o???vb?g???y??v?or????r?o????????r??v?r";
        var actual = Day4.CalculateFewestInstructions(barcode);

        Assert.Equal(16, actual);
    }

    [Fact]
    public void CalculateFewestInstructions_WhenOnlyOneColorIsLegible_ShouldReturnOne()
    {
        var barcode =
            "??b?????";
        var actual = Day4.CalculateFewestInstructions(barcode);

        Assert.Equal(1, actual);
    }
    
    [Fact]
    public void CalculateFewestInstructions_WhenShorterSequencesConflict_ShouldReturnFewestValidInstructions()
    {
        var barcode =
            "o??v???y";
        var actual = Day4.CalculateFewestInstructions(barcode);

        Assert.Equal(5, actual);
    }
}