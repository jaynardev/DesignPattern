namespace Behavioural_Bridge
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Welcome to Behavioural Design Pattern.");
            Console.BackgroundColor = ConsoleColor.Red;
            Console.WriteLine("");
            Console.WriteLine("=> Bridge Design Pattern");
            Console.ResetColor();

            var travelPackages = new List<ITravelPackage>
        {
            new Flight { FlightNumber = "AI101", Price = 500 },
            new Hotel { HotelName = "Grand Hotel", PricePerNight = 150, Nights = 3 },
            new CarRental { CarModel = "Toyota Camry", PricePerDay = 40, Days = 5 }
        };

            var costVisitor = new CostVisitor();
            var itineraryVisitor = new ItineraryVisitor();

            foreach (var package in travelPackages)
            {
                package.Accept(costVisitor);
                package.Accept(itineraryVisitor);
            }

            Console.WriteLine($"Total Cost: {costVisitor.TotalCost}");
            Console.WriteLine("Itinerary:");
            Console.WriteLine(itineraryVisitor.Itinerary);

            Console.WriteLine("\n Thank You. :)");
            Console.WriteLine("Press any key to exit.");
            Console.ReadLine();
        }
    }
}
