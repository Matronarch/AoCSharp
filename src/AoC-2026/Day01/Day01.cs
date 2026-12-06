static class Day01
{
    public static int PartOne(string input)
    {
        int multipliedOccurences = 1;

        var sortedIdOccurences = GetIdOccurences(input).OrderByDescending(id => id.Value).ToList();

        for(int i = 0; i < Math.Min(3, sortedIdOccurences.Count); i++)
        {
            multipliedOccurences *= sortedIdOccurences[i].Key;
        }

        return multipliedOccurences;
    }

    public static int PartTwo(string input)
    {
        int multipliedOccurences = 1;

        var sortedIdOccurences = GetIdOccurences(input).OrderBy(id => id.Value).ToList();

        for(int i = 0; i < Math.Min(3, sortedIdOccurences.Count); i++)
        {
            multipliedOccurences *= sortedIdOccurences[i].Key;
        }

        return multipliedOccurences;
    }

    public static Dictionary<int, int> GetIdOccurences(string idList)
    {
        Dictionary<int, int> idOccurences = [];

        string[] splitIds = idList.Split("\n");

        foreach(string id in splitIds)
        {
            int parsedId = int.Parse(id);

            if (!idOccurences.TryAdd(parsedId, 1))
            {
                idOccurences[parsedId] += 1;
            }
        }

        return idOccurences;
    }
}