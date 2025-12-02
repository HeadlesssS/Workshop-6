class Program
{
    static void Main()
    {
        int[] nums = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19, 20, 21, 22 };

        // Create an instance
        processno p = new processno();

        Console.WriteLine("Even Numbers:");
        p.ProcessNumbers(nums, n => n % 2 == 0);

        Console.WriteLine("\nNumbers Greater Than 10:");
        p.ProcessNumbers(nums, n => n > 10);
    }
}