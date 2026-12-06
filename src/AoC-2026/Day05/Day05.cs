static class Day05
{
    public static int PartOne(string input)
    {
        int totalNumbers = 0;
        HashSet<int> distinctNumbers = [0];

        string[] commands = input.Replace("[", "").Replace("]", "").Split(" ");

        for(int i = -1; i < commands.Length; i++)
        {
            for(int j = -1; j < commands.Length; j++)
            {
                foreach(string command in commands)
                {
                    int currentNumber = 0;

                    currentNumber = i >= 0 ? ButtonResponse(commands[i], currentNumber) : 0;
                    currentNumber = j >= 0 ? ButtonResponse(commands[j], currentNumber) : 0;
                    currentNumber = ButtonResponse(command, currentNumber);

                    distinctNumbers.Add(currentNumber);
                }
            }
        }

        foreach(int number in distinctNumbers)
        {
            totalNumbers += number;
        }

        return totalNumbers;
    }

    public static string PartTwo(string input)
    {
        return "";
    }

    public static int ButtonResponse(string command, int currentNumber)
    {
        if(command.Contains("->"))
        {
            string[] swappedValues = command.Split("->");
            string updatedNumber = currentNumber.ToString().Replace(swappedValues[0], swappedValues[1]);

            return int.Parse(updatedNumber);
        }

        if (command.Contains('/'))
        {
            int divisor = int.Parse(command[1..]);

            return currentNumber / divisor;
        }

        if (command.Contains('*'))
        {
            int multiplier = int.Parse(command[1..]);

            return currentNumber * multiplier;
        }

        switch (command)
        {
            case "oct":
                int place = 1;
                int octalNumber = 0;

                for (int i = currentNumber; i > 0; i /= 8)
                {
                    octalNumber += i % 8 * place;
                    place *= 10; 
                    currentNumber /= 8;
                }

                return octalNumber;
            
            case "bksp":
                if(currentNumber < 10){ return 0; }

                string updatedNumber = currentNumber.ToString()[..^1];

                return int.Parse(updatedNumber);

            default:
                if(currentNumber == 0){ return int.Parse(command); }

                updatedNumber = currentNumber.ToString() + command;

                return int.Parse(updatedNumber);
        }
    }
}