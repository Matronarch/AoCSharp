static class Day01
{
    public static int Solve(string input)
    {
        string[] splitIds = input.Split("\n");
        Array.Sort(splitIds);

        int[] maxOccurences = new int[3];
        List<int> applicableIds = new List<int>();

        int pointer = 0;

        while(pointer < splitIds.Length)
        {
            int currentOccurences = 1;  

            while(pointer + 1 < splitIds.Length && splitIds[pointer] == splitIds[pointer + 1])
            {
                currentOccurences++;
                pointer++;
            }

            if(currentOccurences > maxOccurences[0])
            {
                int id = int.Parse(splitIds[pointer]);

                if(currentOccurences > maxOccurences[2])
                {
                    applicableIds.Insert(0, id);
                } else if(currentOccurences > maxOccurences[1])
                {
                    applicableIds.Insert(1, id);
                } else {applicableIds.Insert(2,id);}

                maxOccurences[0] = currentOccurences;
                Array.Sort(maxOccurences);
            }

            pointer++;
        }

        return applicableIds[0] * applicableIds[1] * applicableIds[2];
    }
}