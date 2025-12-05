using System;
using System.Collections.Generic;

namespace HangmanGame
{
    class Hangman
    {
        private string secretWord;
        private HashSet<char> guessedLetters;
        private int lives;

        private List<string> wordList = new List<string>()
        {
            "apple", "banana", "computer", "school",
            "monitor", "keyboard", "purple", "window"
        };

        public Hangman()
        {
            guessedLetters = new HashSet<char>();
            lives = 6;
            Random rand = new Random();
            secretWord = wordList[rand.Next(wordList.Count)];
        }

        public void Start()
        {
            Console.Clear();
            Console.WriteLine("==== HANGMAN GAME ====");
            Console.WriteLine("Guess the word by typing letters!");
            Console.WriteLine($"You have {lives} lives.\n");

            while (lives > 0)
            {
                DisplayWord();
                Console.Write("\nEnter a letter: ");

                string input = Console.ReadLine().ToLower();

                if (string.IsNullOrWhiteSpace(input) || input.Length != 1)
                {
                    Console.WriteLine("Please enter *one* letter.");
                    continue;
                }

                char letter = input[0];

                if (guessedLetters.Contains(letter))
                {
                    Console.WriteLine("You already guessed that letter.");
                    continue;
                }

                guessedLetters.Add(letter);

                if (secretWord.Contains(letter))
                {
                    Console.WriteLine("Correct!");

                    if (CheckWin())
                    {
                        Console.WriteLine("\nYou won! The word was: " + secretWord);
                        return;
                    }
                }
                else
                {
                    lives--;
                    Console.WriteLine($"Wrong! Lives left: {lives}");
                }
            }

            Console.WriteLine("\nGame Over!");
            Console.WriteLine("The word was: " + secretWord);
        }

        private void DisplayWord()
        {
            Console.Write("Word: ");

            foreach (char c in secretWord)
            {
                if (guessedLetters.Contains(c))
                    Console.Write(c + " ");
                else
                    Console.Write("_ ");
            }

            Console.WriteLine();
        }

        private bool CheckWin()
        {
            foreach (char c in secretWord)
            {
                if (!guessedLetters.Contains(c))
                    return false;
            }
            return true;
        }
    }
}