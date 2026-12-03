using System;
namespace NumberGuessingGame
{
    class Program
    {
        static void Main()
        {
            Menu menu = new Menu();
            Game game = new Game();
            while (true)
            {
                int menuOption = menu.DisplayMenu();

                if (menuOption == 1)
                {
                    while (true)
                    {
                        game.StartGame();

                        int playAgainOption = menu.MenuPlayAgain();
                        if (playAgainOption == 1)
                        {
                            continue;
                        }
                        else if (playAgainOption == 0)
                        {
                            menu.MenuExit();
                            break;
                        }
                    }
                    break;
                }
                else if (menuOption == 2)
                {
                    int instructionsOption = menu.GameInstructions();
                    if (instructionsOption == 1)
                    {
                        continue;
                    }
                }
                else if (menuOption == 3)
                {
                    menu.MenuExit();
                    break;
                }
            }
        }
    }
}