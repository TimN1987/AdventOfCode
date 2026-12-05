using System.Globalization;

namespace AOC2026.Days;

public class Day5
{
    private string[] _buttons = File.ReadAllText("../../Data/2026/day5.txt")
        .Trim('[', ']')
        .Split("] [", StringSplitOptions.None);
    private int[] _possibleNumbers = new int[10000];

    public int PartOne()
    {
        foreach (string button in _buttons)
        {
            int result = PressButton(button, 0);
            _possibleNumbers[result] = result;
        }

        _possibleNumbers = TryAllButtons().ToArray();
        _possibleNumbers = TryAllButtons().ToArray();

        return _possibleNumbers.Sum();
    }

    public int PartTwo()
    {
        int oldSum = _possibleNumbers.Sum();
        int newSum = 0;

        while (oldSum != newSum)
        {
            oldSum = newSum;
            _possibleNumbers = TryAllButtons().ToArray();
            newSum = _possibleNumbers.Sum();
        }

        return newSum;
    }

    private int[] TryAllButtons()
    {
        int[] output = new int[10000];
        
        for (int i = 0; i < 10000; ++i)
        {
            if (_possibleNumbers[i] > 0)
            {
                foreach (string button in _buttons)
                {
                    int result = PressButton(button, _possibleNumbers[i]);
                    if (result >= 10000)
                        continue;
                    output[result] = result;
                }
            }
        }

        return output;
    }

    private int PressButton(string button, int num)
    {
        if (button[0] == '*')
            return num * int.Parse(button[1..]);
        if (button[0] == '/')
            return num / int.Parse(button[1..]);
        if (button == "oct")
            return ToOct(num);
        if (button == "bksp")
            return num / 10;
        if (int.TryParse(button, out int n))
            return num * 10 + n;
        if (button.Contains("->"))
            return DigitSwitch(num, button[0], button[^1]);
        return 0;
    }

    private int ToOct(int dec)
    {
        int oct = 0, multiplier = 1;

        while (dec > 0)
        {
            oct += dec % 8 * multiplier;
            dec /= 8;
            multiplier *= 10;
        }

        return oct;
    }

    private int DigitSwitch(int num, char oldDigit, char newDigit)
    {
        char[] number = num.ToString().ToCharArray();
        
        for (int i = 0; i < number.Length; ++i)
        {
            if (number[i] == oldDigit)
                number[i] = newDigit;
        }

        return int.Parse(number);
    }
}