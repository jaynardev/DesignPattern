namespace Behavioural_Command
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Welcome to Behavioural Design Pattern.");
            Console.BackgroundColor = ConsoleColor.Red;
            Console.WriteLine("Command Design Pattern can be used to manage travel bookings, encapsulating each booking operation as a command object. This approach makes it easy to add new booking types or modify existing ones without changing the client code");
            Console.WriteLine("=> Command Design Pattern");
            Console.ResetColor();

            TravelBookingSystem bookingSystem = new TravelBookingSystem();

            ICommand bookFlight = new BookFlightCommand(bookingSystem, "Flight to Paris");
            ICommand bookHotel = new BookHotelCommand(bookingSystem, "Hotel in Paris");
            ICommand bookCarRental = new BookCarRentalCommand(bookingSystem, "SUV rental");

            TravelAgent travelAgent = new TravelAgent();
            travelAgent.AddCommand(bookFlight);
            travelAgent.AddCommand(bookHotel);
            travelAgent.AddCommand(bookCarRental);

            travelAgent.ExecuteCommands();


            Console.WriteLine("\n Thank You. :)");
            Console.WriteLine("Press any key to exit.");
            Console.ReadLine();
        }
    }
}
