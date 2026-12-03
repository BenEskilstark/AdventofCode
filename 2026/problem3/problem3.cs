namespace Year2026;

using Coord = (int X, int Y);
public class Problem3
{
    public static void Solve()
    {
        string file = "2026/problem3/input.txt";
        Grid<char> trees = Grid<char>.CharsFromFile(file);
        int sideLength = Math.Max(trees.Width, trees.Height);

        int numSquares = 0;
        trees.ForEach((pos, val) =>
        {
            if (val != '#') return;
            (1..sideLength).ForEach(i =>
            {
                if (IsSquare(trees, pos, i)) numSquares++;
            });
        });
        numSquares.WriteLine("Part 1:");

        int numSquares2 = 0;
        trees.ForEach((pos, val) =>
        {
            if (val != '#') return;
            (1..sideLength).ForEach(i =>
            {
                numSquares2 += NumRotatedSquares(trees, pos, i);
            });
        });
        numSquares2.WriteLine("Part 2:");
    }


    private static bool IsSquare(Grid<char> trees, Coord pos, int s)
    {
        return trees.At((pos.X + s, pos.Y)) == '#'
            && trees.At((pos.X, pos.Y + s)) == '#'
            && trees.At((pos.X + s, pos.Y + s)) == '#';
    }


    private static int NumRotatedSquares(Grid<char> trees, Coord pos, int s)
    {
        int num = 0;
        for (int i = 0; i < s; i++)
        {
            if (trees.At((pos.X + (s - i), pos.Y + i)) == '#'
                && trees.At((pos.X - i, pos.Y + (s - i))) == '#'
                && trees.At((pos.X + (s - 2 * i), pos.Y + s)) == '#'
            ) num++;
        }
        return num;
    }

}