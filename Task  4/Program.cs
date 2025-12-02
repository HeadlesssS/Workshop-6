using System;
using System.Linq;

class Program
{
    static void Main()
    {
        var numbers = new List<int> { 1, 2, 3, 4, 5 };

        var squares = numbers.Select(n => n * n);

        Console.WriteLine("Squared Numbers:");
        foreach (var s in squares)
            Console.WriteLine(s);

        var books = new List<Book>
{
        new Book { Title = "C# Deep Dive", Price = 1500 },
        new Book { Title = "Intro to Java", Price = 800 },
        new Book { Title = "LINQ Mastery", Price = 1200 }
};

        var premiumBooks = books.Where(b => b.Price > 1000);

        Console.WriteLine("\nPremium Books:");
        foreach (var book in premiumBooks)
            Console.WriteLine(book.Title + " - Rs." + book.Price);

        var students = new List<Student>
{
        new Student { Name = "Ramesh" },
        new Student { Name = "Aarav" },
        new Student { Name = "Binita" },
        new Student { Name = "Kritika" },
        new Student { Name = "Saroj" }
};

        var sorted = students.OrderBy(s => s.Name);

        Console.WriteLine("\nSorted Students:");
        foreach (var s in sorted)
            Console.WriteLine(s.Name);


    }


}
