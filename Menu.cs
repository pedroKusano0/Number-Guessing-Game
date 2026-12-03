public class Menu
{
    public int DisplayMenu()
    {
        while (true)
        {
            Console.WriteLine("================================");
            Console.WriteLine("      Number Guessing Game      ");
            Console.WriteLine("================================");

            Console.WriteLine("1. Start Game");
            Console.WriteLine("2. Instructions");
            Console.WriteLine("3. Exit");

            Console.Write("Please select an option (1-3): ");

            if (!int.TryParse(Console.ReadLine(), out int option) || option < 1 || option > 3)
            {
                Console.WriteLine("Invalid input. Please enter a number between 1 and 3.");
                continue;
            }
            return option;
        }
    }

    public int GameInstructions()
    {
        while (true)
        {
            Console.WriteLine("========================");
            Console.WriteLine("      Instructions      ");
            Console.WriteLine("========================");

            Console.WriteLine("1- The computer will guess a random number between 1 and 100");
            Console.WriteLine("2- You are going to choose a number");
            Console.WriteLine("3- The computer will check if the number that you chose is the correct number");
            Console.WriteLine("4- If it is, you win the game. Else you will have other chances to guess the number");
        
            Console.WriteLine("Text '1' to go back to the menu");
            if (!int.TryParse(Console.ReadLine(), out int option) || option != 1)
            {
                Console.WriteLine("Invalid input. Please enter '1' to go back to the menu.");
                continue;
            }
            return option;
        }
    }

    public void MenuStartGame()
    {
        Console.WriteLine("I'm thinking of a number between 1 and 100");
    }

    public int MenuNumberGuess()
    {
        while (true)
        {
            Console.Write("Enter your guess: ");

            if(!int.TryParse(Console.ReadLine(), out int guess))
            {
                Console.WriteLine("Invalid Input. Please enter a valid number.");
                continue;
            }
            else if (guess < 1 || guess > 100)
            {
                Console.WriteLine("Invalid Input. Please enter a number between 1 and 100.");
                continue;
            }
            else
            {
                return guess;
            }
        }
    }

    public void MenuTooHigh()
    {
        Console.WriteLine("Too high! Try again.");
    }

    public void MenuTooLow()
    {
        Console.WriteLine("Too low! Try again.");
    }

    public void MenuCorrectGuess()
    {
        Console.WriteLine("Congratulations! You guessed the correct number!");
    }

    public int MenuPlayAgain()
    {
        while (true)
        {
            Console.Write("Enter 1 to play again or 0 to exit: ");
            if (!int.TryParse(Console.ReadLine(), out int option))
            {
                Console.WriteLine("Invalid input. Please enter 1 or 0");
                continue;
            }
            else if (option != 1 && option != 0)
            {
                Console.WriteLine("Invalid input. Please enter 1 or 0");
                continue;
            }
            else
            {
                return option;
            }
        }
    }

    public void MenuExit()
    {
        Console.WriteLine("Thank you for playing! Goodbye!");
    }
}