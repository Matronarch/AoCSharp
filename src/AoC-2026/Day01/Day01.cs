static class Day01
{
    public static int PartOne(string input)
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

    public static int PartTwo(string input)
    {
        string[] splitIds = input.Split("\n");
        Array.Sort(splitIds);

        int[] minOccurences = {int.MaxValue,int.MaxValue,int.MaxValue};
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

            if(currentOccurences < minOccurences[2])
            {
                int id = int.Parse(splitIds[pointer]);

                if(currentOccurences < minOccurences[0])
                {
                    applicableIds.Insert(0,id);
                } else if(currentOccurences < minOccurences[1])
                {
                    applicableIds.Insert(1,id);
                } else {applicableIds.Insert(2,id);}

                minOccurences[2] = currentOccurences;
                Array.Sort(minOccurences);
            }

            pointer++;
        }

        return applicableIds[0] * applicableIds[1] * applicableIds[2];
    }
}