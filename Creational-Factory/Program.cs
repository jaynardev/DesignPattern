namespace Creational_Factory
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Welcome to Creation Design Pattern.");
            Console.BackgroundColor = ConsoleColor.Red;
            Console.WriteLine("=> Factory Pattern");
            Console.ResetColor();

            BookingServiceFactory.GetBookingService(BookingServiceFactory.ServiceType.Hotel).GetPrice();

            Console.WriteLine("\n Thank You. :)");
            Console.WriteLine("Press any key to exit.");
            Console.ReadLine();

        }
    }
}
