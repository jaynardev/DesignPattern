namespace Creational_AbstractFactory
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Welcome to Creation Design Pattern.");
            Console.BackgroundColor = ConsoleColor.Red;
            Console.WriteLine("Abstract Factory Pattern");
            Console.ResetColor();
            IFlightBookingFactory travelFackFactory = new TravelPackFlightBookingFactory();
            TravelBookingSystem booking = new TravelBookingSystem(travelFackFactory);
            booking.BookFlight();


            Console.WriteLine("\n Thank You. :)");
            Console.WriteLine("Press any key to exit.");
            Console.ReadLine();
        }
    }
}
