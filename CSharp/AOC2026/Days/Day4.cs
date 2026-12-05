namespace AOC2026.Days;

public class Day4
{
    private string[] _data = File.ReadAllLines("../../Data/2026/day4.txt");

    public int PartOne()
    {
        int count = 0;

        foreach (string code in _data)
        {
            count += FindInstructions(code);
        }

        return count;
    }

    public int PartTwo()
    {   
        string newCode = String.Join("", _data);

        return FindInstructions(newCode);
    }

    private int FindInstructions(string code)
    {
        if (code[0] == '?')
        {
            return code.Length == 1 ? 1 : FindInstructions(code[1..]);
        }
        
        for (int i = 1; i < code.Length; ++i)
        {
            if (CheckPattern(code, code[..i]))
            {
                return i;
            }
        }
        
        return code.Length;
    }

    private bool CheckPattern(string code, string pattern)
    {
        char[] testPattern = pattern.ToCharArray();

        for (int i = 0; i < code.Length; ++i)
        {
            if (testPattern[i % pattern.Length] == '?')
                testPattern[i % pattern.Length] = code[i]; 
            if (code[i] == '?' || code[i] == testPattern[i % pattern.Length])
                continue;
            
            return false;
        }

        return true;
    }
}