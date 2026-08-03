Console.Write("Please input a string: ");
        string text = Console.ReadLine();

        int spaces = CountSpaces(text);

        Console.WriteLine($"\"{text}\" contains {spaces} spaces");
    

    static int CountSpaces(string text)
    {
        int count = 0;

        foreach (char letter in text)
        {
            if (letter == ' ')
            {
                count++;
            }
        }

        return count;
    }
