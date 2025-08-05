namespace diamond_pattern
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter the number of rows (half of the diamond height): ");
            int n;

            
            while (!int.TryParse(Console.ReadLine(), out n) || n <= 0)
            {
                Console.Write("Please enter a positive integer: ");
            }

            Console.WriteLine("\nDiamond Pattern:\n");

            // Upper half
            for (int i = 1; i <= n; i++)
            {
                
                for (int j = 1; j <= n - i; j++)
                    Console.Write(" ");

                
                for (int k = 1; k <= 2 * i - 1; k++)
                    Console.Write("*");

                Console.WriteLine();
            }

            // Lower half
            for (int i = n - 1; i >= 1; i--)
            {
                
                for (int j = 1; j <= n - i; j++)
                    Console.Write(" ");

                
                for (int k = 1; k <= 2 * i - 1; k++)
                    Console.Write("*");

                Console.WriteLine();
            }
        }
    }
}
