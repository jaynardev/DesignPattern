namespace Creational_Builder
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Welcome to Creation Design Pattern.");
            Console.BackgroundColor = ConsoleColor.Red;
            Console.WriteLine("=> Builder Pattern");
            Console.ResetColor();
            FlightBookingBuilder builder = new FlightBookingBuilder();
            FlightBookingDirector director = new FlightBookingDirector(builder);
            var flightBooking = director.Construct("Providr", 500, 10, new List<string> { "Features A", "Features B" });
            Console.WriteLine(flightBooking);
            Console.WriteLine("\n Thank You. :)");
            Console.WriteLine("Press any key to exit.");
            Console.ReadLine();
        }
    }
}
