namespace AdventOfCode2026;

public class Day2
{
    public int CalculateDistance(string block, string program)
    {
        var blocks = CalculateNumberOfBlocksInAProgram(block, program);

        var max = blocks * block.Length;
        var remainder = block.Length - block.IndexOf(program[^1..]);
        var distance = max - remainder;

        return distance;
    }

    private static int CalculateNumberOfBlocksInAProgram(string block, string program)
    {
        var prevWaypoint = 0;
        var blocks = 1;
        foreach (var waypoint in program)
        {
            var indexInABlock = block.IndexOf(waypoint);
            if (indexInABlock < prevWaypoint || indexInABlock == prevWaypoint)
            {
                blocks++;
            }

            prevWaypoint = indexInABlock;
        }

        return blocks;
    }

    public int CalculateRearrangedInstructionsDistance(string block, string program)
    {
        var orderedProgram = program.OrderByDescending(x => block.IndexOf(x) == 0 ? block.Length : block.IndexOf(x))
            .ToArray();

        var distance = CalculateDistance(block, new string(orderedProgram));

        return distance;
    }
}