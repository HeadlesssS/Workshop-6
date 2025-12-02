namespace Task6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var bookings = new List<TourBooking>()
        {
             new TourBooking { CustomerName="Aryan", Destination="Pokhara", Price=8000, DurationInDays=3, IsInternational=false },
            new TourBooking { CustomerName="Bhoj", Destination="Thailand", Price=35000, DurationInDays=5, IsInternational=true },
            new TourBooking { CustomerName="Pawan", Destination="Chitwan", Price=12000, DurationInDays=4, IsInternational=false },
            new TourBooking { CustomerName="Sajal", Destination="Dubai", Price=50000, DurationInDays=7, IsInternational=true },
            new TourBooking { CustomerName="Bijay", Destination="Mustang", Price=15000, DurationInDays=6, IsInternational=false }
        };
            var filteredTours = bookings
                .Where(t => t.Price > 10000 && t.DurationInDays > 4);

            var projectedTours = filteredTours
                .Select(t => new
                {
                    CustomerName = t.CustomerName,
                    Destination = t.Destination,
                    Category = t.IsInternational ? "International" : "Domestic",
                    Price = t.Price
                });

            var finalList = projectedTours
                .OrderBy(t => t.Category)          
                .ThenBy(t => t.Price);            

            Console.WriteLine("FINAL TOUR SUMMARY REPORT");
            foreach (var t in finalList)
            {
                Console.WriteLine($"Customer: {t.CustomerName}");
                Console.WriteLine($"Destination: {t.Destination}");
                Console.WriteLine($"Category: {t.Category}");
                Console.WriteLine($"Price: Rs. {t.Price}");
                Console.WriteLine("------------------------------------");
            }
        }
    }
}