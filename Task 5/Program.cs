namespace Task_5
{
    internal class Program
    {
        static void Main()
        {
            var cashiers = new List<CashierSales>
{
    new CashierSales { Name = "Asha", Sales = 15000 },
    new CashierSales { Name = "Bijay", Sales = 18000 },
    new CashierSales { Name = "Sita", Sales = 9000 },
    new CashierSales { Name = "Raju", Sales = 22000 }
};

            int totalCashiers = cashiers.Count();
            double totalSales = cashiers.Sum(c => c.Sales);
            double highest = cashiers.Max(c => c.Sales);
            double lowest = cashiers.Min(c => c.Sales);
            double average = cashiers.Average(c => c.Sales);

            Console.WriteLine($"Total cashiers: {totalCashiers}");
            Console.WriteLine($"Total sales: {totalSales}");
            Console.WriteLine($"Highest sale: {highest}");
            Console.WriteLine($"Lowest sale: {lowest}");
            Console.WriteLine($"Average sale: {average}");




            var applicants = new List<Applicant>
{
    new Applicant { Name = "Ram", Age = 17 },
    new Applicant { Name = "Sita", Age = 19 },
    new Applicant { Name = "Hari", Age = 21 }
};

            bool anyUnder18 = applicants.Any(a => a.Age < 18);
            bool allAbove16 = applicants.All(a => a.Age > 16);

            Console.WriteLine($"Any applicant under 18? {anyUnder18}");
            Console.WriteLine($"All applicants above 16? {allAbove16}");




            var songs = new List<Music>
{
    new Music { Title = "Skyline", Duration = 180 },
    new Music { Title = "Golden Hour", Duration = 260 },
    new Music { Title = "Night Drive", Duration = 420 },
    new Music { Title = "Epic Saga", Duration = 720 }
};

            var firstSong = songs.First();
            var lastSong = songs.Last();

            var firstAbove4Min = songs.FirstOrDefault(s => s.Duration > 240); // 4 minutes

            var safeLongSong = songs.FirstOrDefault(s => s.Duration > 600); // >10 mins
                                                                            // Could be null — that's the whole point.

            Console.WriteLine($"First song: {firstSong.Title}");
            Console.WriteLine($"Last song: {lastSong.Title}");

            Console.WriteLine($"First song > 4 minutes: {firstAbove4Min?.Title}");

            Console.WriteLine($"First song > 10 minutes (safe): {safeLongSong?.Title ?? "None"}");

        }
    }
}
