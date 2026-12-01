namespace Year2026;

public class Problem1
{
    public static void Solve()
    {
        string file = "2026/problem1/input.txt";
        Dict<int, int> freq = new(0);
        File.ReadAllText(file)
            .GetNums()
            .ForEach(c => freq[c]++);

        freq.Keys.ToList()
            .FSort((a, b) => freq[b] - freq[a])
            .Take(3).WriteLine()
            .Aggregate(1, (a, b) => a * b)
            .WriteLine("Part 1:");

        freq.Keys.ToList()
            .FSort((a, b) => freq[a] - freq[b])
            .Take(3).WriteLine()
            .Aggregate(1, (a, b) => a * b)
            .WriteLine("Part 2:");
    }

}