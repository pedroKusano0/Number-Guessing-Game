public class Game
{
    Menu menu = new Menu();
    Random random = new Random();
    public void StartGame()
    {
        int correctNumber = random.Next(1, 101);

        menu.MenuStartGame();
        while (true)
        {
            int guess = menu.MenuNumberGuess();
            if (guess > correctNumber)
            {
                menu.MenuTooHigh();
                continue;
            }
            else if (guess < correctNumber)
            {
                menu.MenuTooLow();
                continue;
            }
            else
            {
                menu.MenuCorrectGuess();
                break;
            }
        }
    }
}