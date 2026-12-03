static class Day03
{
    public static int PartOne(string input)
    {
        int squares = 0;

        string[] grid = input.Split("\n");

        for(int i = 0; i < grid.Length; i++)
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

    public static string PartTwo(string input)
    {
        return "";
    }
}