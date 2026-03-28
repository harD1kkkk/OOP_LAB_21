class Program
{
    static void Main()
    {
        while (true)
        {
            Console.WriteLine("1 - Test MiniFootball");
            Console.WriteLine("0 - Exit");

            int choice = int.Parse(Console.ReadLine());

            if (choice == 1)
            {
                MiniFootball game = new MiniFootball();
                game.Input();

                Console.WriteLine("\nObject:");
                Console.WriteLine(game);

                // копіювання
                MiniFootball copy = new MiniFootball(game);
                Console.WriteLine("\nCopy:");
                Console.WriteLine(copy);
            }
            else break;
        }
    }
}
