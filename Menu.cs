public class Menu
{
    public void DisplayMenu()
    {
        Console.WriteLine("================================");
        Console.WriteLine("      Number Guessing Game      ");
        Console.WriteLine("================================");

        Console.WriteLine("1. Start Game");
        Console.WriteLine("2. Instructions");
        Console.WriteLine("3. Exit");

        Console.Write("Please select an option (1-3): ");

        int option = Convert.ToInt32(Console.ReadLine());
        return option;
    }
}