using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace FindNum
{
    internal class Program
    {
        public int chanceCount = 5;
        public int targetNum;
        static void Main(string[] args)
        {
            string Name;
            Console.WriteLine("Welcome to Fine Number Game :)");
            Console.WriteLine("Please enter the User Name:");
            Name = Console.ReadLine();
            Console.WriteLine("Welcome " + Name);
            Console.WriteLine("Let's start the Game.");
            
            Program game = new Program();
            game.RandomNum();
            while (game.chanceCount > 0)
            {
                Console.WriteLine("Guess the number (1~50)");
                string intput = Console.ReadLine();
                int guess = game.ChangeInt(intput);

                 if (game.Decision(guess) == true)
                {
                    break;
                }
            }

            if (game.chanceCount == 0)
            {
                Console.WriteLine("Game Over... The answer was " + game.targetNum);
            }
        }

        public void RandomNum()
        {
            Random rand = new Random();
            targetNum = rand.Next(1,51);
        }

        public int ChangeInt(string input)
        {
            int result;
            if (int.TryParse(input, out result))
            {
                return result;
            }
            else
            {
                Console.WriteLine("Please enter only numbers!");
                return 0;
            }
        }

        public bool Decision(int guess)
        {
            if (guess == targetNum)
            {
                Console.WriteLine("Congratulations! You got it!");
                return true;
            }
            else
            {
                chanceCount--;
                Console.WriteLine("Wrong! Remaining chances: " + chanceCount);
                if (guess < targetNum)
                {
                    Console.WriteLine("Target Number is higher than your answer.");
                }
                else
                {
                    Console.WriteLine("Target Number is lower than your answer.");
                }
                    return false;
            }
        }
    }
}


/* Pseudocode 
 Intro: Enter the Name
 Ready: Random number target (Range 1 - 50)
 Try number setting: 0
 Start Repeat
 - Enter: message to user "example: Enter the Number"
 - Change: the number change to int
 - Count: chance count ++
 Decision
 - If input == Target 
    - Correct message
    - End
 - else input != Target
    - Worng message
    - Show the chance number
    - Restart
 End Game*/