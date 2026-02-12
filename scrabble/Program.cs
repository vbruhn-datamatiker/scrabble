using System;
namespace scrabble
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                //Headline, make in uppercase
                string scrabble = "Scrabble";
                Console.BackgroundColor = ConsoleColor.Green;
                Console.WriteLine(scrabble.ToUpper());
                Console.ResetColor();

                string userInput = Console.ReadLine().ToLower();

                int score = 0;
                int totalScore = 0;

                char[] word = userInput.ToArray();

                for (int i = 0; i < word.Length; i++)
                {
                    char letter = word[i];
                    //Hent nuværende bogstav
                    switch (char.ToLower(letter)) 
                    {
                        // 1 point 
                        case 'e':
                        case 'a':
                        case 'n':
                        case 'r':
                            score = 1;
                            break;

                        // 2 point
                        case 'd':
                        case 'l':
                        case 'o':
                        case 's':
                        case 't':
                            score = 2;
                            break;

                        // 3 point
                        case 'b':
                        case 'i':
                        case 'k':
                        case 'f':
                        case 'g':
                        case 'm':
                        case 'u':
                        case 'v':
                            score = 3;
                            break;

                        // 4 point
                        case 'h':
                        case 'j':
                        case 'p':
                        case 'y':
                        case 'æ':
                        case 'ø':
                        case 'å':
                            score = 4;
                            break;

                        // 8 point
                        case 'c':
                        case 'x':
                        case 'z':
                        case 'w':
                        case 'q':
                            score = 8;
                            break;

                        //Anything else but the assigned letters will assign 0 score
                        default:
                            score = 0;
                            break;
                    }
                    totalScore += score;

                }
                Console.WriteLine($"Your total score is: {totalScore}");
                Thread.Sleep(3000);

            }
        }
    }
}
