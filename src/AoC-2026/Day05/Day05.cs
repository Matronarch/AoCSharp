static class Day05
{
    public static int PartOne(string input)
    {
        int totalNumbers = 0;
        HashSet<int> distinctNumbers = [0];

        string[] commands = input.Split(" ");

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
        if(currentNumber == 0)
        {
            if(command.Length > 3 && !command.Contains("0->"))
            {
                return 0;
            }

            if(command.Length == 3)
            {
                return int.Parse(command[1].ToString());
            }
        }

        switch (command)
        {
            case "[oct]":
                int place = 1;
                int octalNumber = 0;

                for (int i = currentNumber; i > 0; i /= 8)
                {
                    octalNumber += i % 8 * place;
                    place *= 10; 
                    currentNumber /= 8;
                }

                return octalNumber;
            
            case "[bksp]":
                if(currentNumber < 10) { return 0; }

                string number = currentNumber.ToString();
                number = number.Remove(number.Length - 1);
                return int.Parse(number);
        }

        if(command.Contains("->")){
                string number = currentNumber.ToString().Replace(command[1], command[4]);
                return int.Parse(number);
        }
        if(command.Length == 3){
                string number = currentNumber.ToString() + command[1];
                return int.Parse(number);
        }
        
        if(command.Contains('/')){ return currentNumber / int.Parse(command[2].ToString()); }

        if(command.Contains('*')){ return currentNumber * int.Parse(command[2].ToString()); }
                
        return int.MinValue; 
    }
}