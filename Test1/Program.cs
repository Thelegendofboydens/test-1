class Program
{
    public static void Main(string[] args)
    {
        var r = new Random();
        int number = r.Next(1, 11);

        while (true)
        {
            Console.WriteLine("Guess a number between 1 and 10:");
            string? input = Console.ReadLine();


            if (!int.TryParse(input, out int guess))
            {
                Console.WriteLine("Invalid input. Please enter a number.");
                continue;
            }

            if (guess == number)
            {
                Console.WriteLine("You guessed the number!");
                break;
            }

            Console.WriteLine("Wrong guess. Try again.");
        }
    }
}
