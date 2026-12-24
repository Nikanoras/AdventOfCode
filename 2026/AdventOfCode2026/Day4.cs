namespace AdventOfCode2026;

public static class Day4
{
    private const int IllegibleColor = '?';

    public static int CalculateTotalRequiredInstructions(string[] barcodes)
    {
        return barcodes.Sum(CalculateFewestInstructions);
    }

    public static int CalculateFewestInstructions(string barcode)
    {
        var instructionCount = 1;
        outer: while (true)
        {
            if (instructionCount == barcode.Length)
            {
                return barcode.Length;
            }

            var instructions = barcode.Take(instructionCount).Index().ToDictionary();

            for (var i = instructionCount; i < barcode.Length; i++)
            {
                var color = barcode[i];
                var instructionIndex = i % instructions.Count;
                var instruction = instructions[instructionIndex];

                if (color == instruction || color == IllegibleColor)
                {
                    continue;
                }
                
                if (color != IllegibleColor && instruction == IllegibleColor)
                {
                    instructions[instructionIndex] = color;
                    continue;
                }

                instructionCount++;
                continue outer;
            }

            return instructions.Count;
        }
    }
}