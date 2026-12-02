namespace AOC.Days;

public class Day1
{
    private string[] _lines;

    public Day1()
    {
        _lines = File.ReadAllLines("Days/Inputs/Day1.txt");
    }
    public void Part1()
    {
        Console.WriteLine(CommonCombined(_lines));
    }
    
    public void Part2()
    {
        Console.WriteLine(LeastCombined(_lines));
    }

    private int CommonCombined(string[] lines)
    {
        var distinctCounts = lines
            .GroupBy(x => x)
            .Select(x => new { PartName = x.Key, Count = x.Count()})
            .OrderByDescending(x => x.Count)
            .ToArray();

        int num1 = Int32.Parse(distinctCounts[0].PartName);
        int num2 = Int32.Parse(distinctCounts[1].PartName);
        int num3 = Int32.Parse(distinctCounts[2].PartName);
        
        int total = num1 * num2 * num3;
        
        return total;
    }

    private int LeastCombined(string[] lines)
    {
        var distinctCounts = lines
            .GroupBy(x => x)
            .Select(x => new { PartName = x.Key, Count = x.Count()})
            .OrderBy(x => x.Count)
            .ToArray();
        
        int num1 = Int32.Parse(distinctCounts[0].PartName);
        int num2 = Int32.Parse(distinctCounts[1].PartName);
        int num3 = Int32.Parse(distinctCounts[2].PartName);
        
        int total = num1 * num2 * num3;
        
        return total;
    }
}