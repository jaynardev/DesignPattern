using System.Windows.Input;

namespace Behavioural_Observer
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Welcome to Behavioural Design Pattern.");
            Console.BackgroundColor = ConsoleColor.Red;
            Console.WriteLine("The Observer Design Pattern is perfect for scenarios where an object (the subject) needs to notify other objects (the observers) about changes in its state. In the context of your travel application, this pattern can be used to notify travel agents or customers about updates to flight statuses, hotel availability, or car rental options.");
            Console.WriteLine("=> Observer Design Pattern");
            Console.ResetColor();

            TravelService travelService = new TravelService();

            TravelAgent agent1 = new TravelAgent("Jay Nardev");
            TravelAgent agent2 = new TravelAgent("Manuj Sharma");

            travelService.RegisterObserver(agent1);
            travelService.RegisterObserver(agent2);

            travelService.Availability = "Available";
            travelService.Availability = "Not Available";

            travelService.RemoveObserver(agent1);

            travelService.Availability = "Available Again";


            Console.WriteLine("\n Thank You. :)");
            Console.WriteLine("Press any key to exit.");
            Console.ReadLine();
        }
    }
}
