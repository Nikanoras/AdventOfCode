namespace AdventOfCode2026;

public class Day3
{
    public int CalculateSquares(string map, bool withRotation = true)
    {
        var trees = ParseTrees(map);
        var squares = 0;
        while(trees.TryDequeue(out var tree))
        {
            foreach (var potentialPoint2 in trees)
            {
                var x = potentialPoint2.X - tree.X;
                var y = potentialPoint2.Y - tree.Y;

                if (!withRotation)
                {
                    if (tree.Y != potentialPoint2.Y)
                    {
                        continue;
                    }
                }

                var potentialPoint3 = new Tree(potentialPoint2.X - y, potentialPoint2.Y + x);
                var potentialPoint4 = new Tree(potentialPoint3.X - x, potentialPoint3.Y - y);

                if (trees.Contains(potentialPoint3) &&
                    trees.Contains(potentialPoint4))
                {
                    squares++;
                }
            }
        }

        return squares;
    }

    private static Queue<Tree> ParseTrees(string map)
    {
        var trees = new Queue<Tree>();

        var rows = map.Split(Environment.NewLine);

        foreach (var y in rows.Index())
        {
            foreach (var x in y.Item.Index())
            {
                if (x.Item == '#')
                {
                    trees.Enqueue(new Tree(x.Index, y.Index));
                }
            }
        }

        return trees;
    }

    private record struct Tree(int X, int Y);
}