static class Day03
{
    public static int PartOne(string input)
    {
        int squares = 0;

        string[] grid = input.Split("\n");

        for(int i = 0; i < grid.Length - 1; i++)
        {
            for(int j = 0; j < grid[0].Length - 1; j++)
            {
                if(grid[i][j] == '#')
                {
                    for(int k = j + 1; k < grid[0].Length; k++)
                    {
                        int l = i + (k - j);

                        if(l < grid.Length && grid[i][k] == '#' && grid[l][j] == '#' && grid[l][k] == '#')
                        {
                            squares++;
                        }
                    }
                }
            }
        }

        return squares;
    }

    public static int PartTwo(string input)
    {
        int squares = 0;

        string[] grid = input.Split("\n");

        for(int i = 0; i < grid.Length - 1; i++)
        {
            for(int j = 0; j < grid[0].Length - 1; j++)
            {
                if(grid[i][j] == '#')
                {
                    for(int k = j + 1; k < grid[0].Length; k++)
                    {
                        for(int l = i; l < grid.Length; l++)
                        {
                            int m = j - (l - i);
                            int n = l + (k - j);

                            if(m >= 0 && n < grid.Length && grid[l][k] == '#' && grid[i + (k - j)][m] == '#' && grid[l + (k - j)][k - (l - i)] == '#')
                            {
                                squares++;
                            }
                        }
                    }
                }
            }
        }

        return squares;
    }
}