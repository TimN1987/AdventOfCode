using System.Security.Cryptography.X509Certificates;

namespace AOC2026.Days;

public class Day3
{
    private string[] _data = File.ReadAllLines("../../Data/2026/day3.txt");

    public int PartOne()
    {
        int squares = 0;
        int height = _data.Length, width = _data[0].Length;

        for (int i = 0; i < height - 1; ++i)
        {
            for (int j = 0; j < width - 1; ++j)
            {
                if (_data[i][j] == '#')
                {
                    squares += FindSquares(i, j, height, width);
                }
            }
        }
        
        return squares;
    }

    public int PartTwo()
    {
        int squares = 0;
        int height = _data.Length, width = _data[0].Length;

        for (int i = 0; i < height - 1; ++i)
        {
            for (int j = 0; j < width - 1; ++j)
            {
                if (_data[i][j] == '#')
                {
                    squares += FindSquares(i, j, height, width);
                    squares += FindRotatedSquares(i, j, height, width);
                }
            }
        }
        
        return squares;
    }

    private int FindSquares(int i, int j, int height, int width)
    {
        int squares = 0;
        int maxSize = Math.Min(height - i, width - j);

        for (int k = 1; k < maxSize; ++k)
        {
            if (_data[i + k][j + k] == '#' && _data[i + k][j] == '#' && _data[i][j + k] == '#')
            {
                squares++;
            }
        }

        return squares;
    }

    public int FindRotatedSquares(int i, int j, int height, int width)
    {
        int squares = 0;
        int remWidth = width - j, remHeight = height - i;

        for (int k = 1; k < remHeight; ++k)
        {
            for (int l = 1; l < remWidth; ++l)
            {
                if (k + l >= remHeight || k > j || j + l - k < 0)
                    continue;

                if (_data[i + k][j + l] == '#' && _data[i + k + l][j + l - k] == '#' && _data[i + l][j - k] == '#')
                {
                    squares++;
                }
            }
        }

        return squares;
    }
}