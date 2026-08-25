namespace Creational_Prototype
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Welcome to Creation Design Pattern.");
            Console.BackgroundColor = ConsoleColor.Red;
            Console.WriteLine("=> Prototype Pattern");
            Console.ResetColor();
            Flight flight = new Flight();
            flight.Airline = "Emirates";
            flight.FlightNumber = "EK-202";
            flight.DepartureTime = DateTime.Now;
            flight.ArrivalTime = DateTime.Now.AddHours(3);
            flight.Price = 500;
            var clonedFlight = flight.Clone();
            clonedFlight.FlightNumber = "EK-203";
            clonedFlight.DepartureTime = DateTime.Now.AddHours(1);
            clonedFlight.ArrivalTime = DateTime.Now.AddHours(4);
            clonedFlight.Price = 600;

            Console.WriteLine("\n Original Flight Details:");
            Console.WriteLine("Airline: {0}, Flight Number: {1}, Departure Time: {2}, Arrival Time: {3}, Price: {4}", flight.Airline, flight.FlightNumber, flight.DepartureTime, flight.ArrivalTime, flight.Price);
            Console.WriteLine("\n Cloned Flight Details:");
            Console.WriteLine("Airline: {0}, Flight Number: {1}, Departure Time: {2}, Arrival Time: {3}, Price: {4}", clonedFlight.Airline, clonedFlight.FlightNumber, clonedFlight.DepartureTime, clonedFlight.ArrivalTime, clonedFlight.Price);
            Console.WriteLine("\n Thank You. :)");
            Console.WriteLine("Press any key to exit.");
            Console.ReadLine();
        }
    }
}
