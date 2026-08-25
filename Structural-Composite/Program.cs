namespace Structural_Composite
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Welcome to Structural Design Pattern.");
            Console.BackgroundColor = ConsoleColor.Red;
            Console.WriteLine("Composite Design Pattern can be used to manage complex travel packages composed of individual travel items, making it easier to handle and extend the system");
            Console.WriteLine("=> Composite Design Pattern");
            Console.ResetColor();

            // Create individual travel components
            ITravelComponent flight1 = new Flight("AI-202", 500);
            ITravelComponent hotel1 = new Hotel("Grand Hyatt", 300);
            ITravelComponent carRental1 = new CarRental("SUV", 150);

            // Create a travel package and add components to it
            Package package1 = new Package("Holiday Package");
            package1.AddTravelComponent(flight1);
            package1.AddTravelComponent(hotel1);
            package1.AddTravelComponent(carRental1);

            // Display details and cost of the travel package
            package1.DisplayDetails();
            Console.WriteLine($"Total Cost: {package1.GetCost()}");


            Console.WriteLine("\n Thank You. :)");
            Console.WriteLine("Press any key to exit.");
            Console.ReadLine();
        }
    }
}
