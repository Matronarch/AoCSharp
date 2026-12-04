static class Day04
{
    public static int PartOne(string input)
    {
        int totalInstructions = 0;

        string[] barcodes = input.Split("\n");

        foreach(string barcode in barcodes){
            for(int i = 1; i <= barcode.Length; i++){
                bool match = true;

                for(int j = 0; j < i; j++)
                {
                    int pointer = barcode.Length - j - 1;

                    if(!ValidateInstruction(barcode, i, barcode[pointer], pointer))
                    {
                        match = false;
                    }
                }

                if (match)
                {
                    totalInstructions += i;
                    break;
                }
            }

        }

        return totalInstructions;
    }

    public static int PartTwo(string input)
    {
        string barcode = input.Replace("\n", "");
    
        return PartOne(barcode);
    }

    public static bool ValidateInstruction(string barcode, int instructionLength, char expectedResponse, int pointer)
    {
        char response = barcode[pointer];

        if(pointer % instructionLength == pointer)
        {
            if(expectedResponse == '?' || response == '?' || response == expectedResponse)
            {
                return true;
            }
        }
        else
        {
            int newPointer = pointer - instructionLength;

            if(expectedResponse == '?')
            {
                return ValidateInstruction(barcode, instructionLength, response, newPointer);
            } 
            if(response == '?' || expectedResponse == response)
            {
                return ValidateInstruction(barcode, instructionLength, expectedResponse, newPointer);
            }
        }

        return false;
    }
}