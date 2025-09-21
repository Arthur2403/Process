using System;
using System.IO;

class WordFinder
{
    static int Main(string[] args)
    {
        try
        {
            if (args.Length != 2)
            {
                Console.Error.WriteLine("Usage: wordFinder.exe <filePath> <word>");
                return 1;
            }

            string filePath = args[0];
            string word = args[1];

            if (!File.Exists(filePath))
            {
                Console.Error.WriteLine("File not found.");
                return 1;
            }

            string text = File.ReadAllText(filePath);

            string[] words = text.Split(new[] { ' ', '\t', '\n', '\r', '.', ',', '!', '?' }, StringSplitOptions.RemoveEmptyEntries);

            int count = 0;
            foreach (string w in words)
            {
                if (w == word)
                {
                    count++;
                }
            }

            Console.WriteLine(count);
            return 0;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            return 1;
        }
    }
}