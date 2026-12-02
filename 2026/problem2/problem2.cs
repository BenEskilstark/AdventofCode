namespace Year2026;

public class Problem2
{
    public static void Solve()
    {
        string file = "2026/problem2/input.txt";
        List<char> instructions = File.ReadAllText(file).ToChars();

        Distance(instructions).WriteLine("Part 1:");
        Dictionary<char, int> sortOrder = new()
        {
            ['r'] = 0,
            ['v'] = 1,
            ['b'] = 2,
            ['g'] = 3,
            ['y'] = 4,
            ['o'] = 5,
        };
        List<char> sortedInstructions = (List<char>)instructions
            .OrderBy(i => sortOrder[i])
            .ToList();

        Distance(sortedInstructions).WriteLine("Part 2:");
    }


    private static int Distance(List<char> instructions)
    {
        List<char> chars = ['r', 'o', 'y', 'g', 'b', 'v'];
        int loc = 0;
        foreach (char next in instructions)
        {
            loc++;
            int i = loc % 6;
            while (chars[i] != next)
            {
                loc++;
                i = i < 5 ? i + 1 : 0;
            }
        }
        return loc;
    }
}