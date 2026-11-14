using System;
using System.Collections.Generic;

/*
 * EXCEEDING REQUIREMENTS:
 * Scripture Library: Instead of hardcoding a single scripture, the program stores a library 
 *    of multiple scriptures (both single verses and verse ranges) and selects one at random.
 * 2. Stretch Challenge: The HideRandomWords method filters out already-hidden words so that 
 *    each press of the Enter key hides new, visible words.
 * 3. Hint System: Added a "hint" command that reveals one randomly chosen hidden word if 
 *    the user gets stuck while practicing.
 */

class Program
{
    static void Main(string[] args)

    { Console.WriteLine("Hello World! This is the ScriptureMemorizer Project.");
        List<Scripture> scriptureLibrary = new List<Scripture>
        {
            new Scripture(
                new Reference("John", 3, 16),
                "For God so loved the world, that he gave his only begotten Son, that whosoever believeth in him should not perish, but have everlasting life."
            ),
            new Scripture(
                new Reference("Proverbs", 3, 5, 6),
                "Trust in the Lord with all thine heart; and lean not unto thine own understanding. In all thy ways acknowledge him, and he shall direct thy paths."
            ),
            new Scripture(
                new Reference("Philippians", 4, 13),
                "I can do all things through Christ which strengtheneth me."
            )
        };

        Random random = new Random();
        Scripture currentScripture = scriptureLibrary[random.Next(scriptureLibrary.Count)];


        string userInput = "";


        while (userInput.ToLower() != "quit" && !currentScripture.IsCompletelyHidden())
        {
            Console.Clear();
            Console.WriteLine(currentScripture.GetDisplayText());
            Console.WriteLine();
            Console.WriteLine("Press Enter to hide words, type 'hint' to reveal a word, or type 'quit' to exit:");
            userInput = Console.ReadLine();

            if (userInput.ToLower() == "hint")
            {
                currentScripture.RevealOneWord();
            }
            else if (userInput.ToLower() != "quit")
            {
                currentScripture.HideRandomWords(3);
            }
        }

        if (currentScripture.IsCompletelyHidden())
        {
            Console.Clear();
            Console.WriteLine(currentScripture.GetDisplayText());
            Console.WriteLine("\nAll words are hidden! Great job practicing.");
        }
    }
}