namespace Behavioural_Mediator
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Welcome to Behavioural Design Pattern.");
            Console.BackgroundColor = ConsoleColor.Red;
            Console.WriteLine("The Mediator Design Pattern is ideal for reducing the complexity of communication between multiple objects by centralizing the interactions in a mediator object. In the context of your travel application, this pattern can be used to manage interactions between different services, such as flight booking, hotel booking, and car rental services.");
            Console.WriteLine("=> Mediator Design Pattern");
            Console.ResetColor();

            ITravelMediator mediator = new TravelMediator();

            ITravelService flightService = new FlightService();
            ITravelService hotelService = new HotelService();
            ITravelService carRentalService = new CarRentalService();

            mediator.RegisterService(flightService);
            mediator.RegisterService(hotelService);
            mediator.RegisterService(carRentalService);

            flightService.Send("Flight to Paris booked.");
            hotelService.Send("Hotel in Paris booked.");
            carRentalService.Send("Car rental in Paris booked.");

            Console.ReadKey();


            Console.WriteLine("\n Thank You. :)");
            Console.WriteLine("Press any key to exit.");
            Console.ReadLine();
        }
    }
}
