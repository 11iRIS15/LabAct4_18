using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        List<string> words = new List<string>();
        List<string> modifiedWords = new List<string>();

        Console.Write("How many words? ");
        int count = int.Parse(Console.ReadLine());

        for (int i = 0; i < count; i++)
        {
            Console.Write("Enter word: ");
            string word = Console.ReadLine();
            words.Add(word);

            string replaced = "";
            foreach (char c in word)
            {
                if ("aeiouAEIOU".Contains(c))
                    replaced += "*";
                else
                    replaced += c;
            }
            modifiedWords.Add(replaced);
        }

        Console.WriteLine("\nOriginal -> Modified");
        for (int i = 0; i < words.Count; i++)
        {
            Console.WriteLine(words[i] + " -> " + modifiedWords[i]);
        }
    }
}

