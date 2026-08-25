namespace Behavioural_Template
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Welcome to Behavioural Design Pattern.");
            Console.BackgroundColor = ConsoleColor.Red;
            Console.WriteLine("Template Method Design Pattern can be used to handle different types of travel bookings while keeping the booking process consistent.");
            Console.WriteLine("=> Template Design Pattern");
            Console.ResetColor();

            TravelBooking flightBooking = new FlightBooking();
            flightBooking.Book();

            Console.WriteLine();

            TravelBooking hotelBooking = new HotelBooking();
            hotelBooking.Book();

            Console.WriteLine();

            TravelBooking carRentalBooking = new CarRentalBooking();
            carRentalBooking.Book();


            Console.WriteLine("\n Thank You. :)");
            Console.WriteLine("Press any key to exit.");
            Console.ReadLine();
        }
    }
}
