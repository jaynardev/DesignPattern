namespace Structural_Flyweight
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Welcome to Structural Design Pattern.");
            Console.BackgroundColor = ConsoleColor.Red;
            Console.WriteLine("Flyweight Design Pattern can be used to manage travel bookings efficiently by sharing common data among similar bookings, reducing memory usage.");
            Console.WriteLine("=> Flyweight Design Pattern");
            Console.ResetColor();

            FlightFactory factory = new FlightFactory();

            var flight1 = factory.GetFlight("AI-202", "Paris");
            flight1.DisplayDetails("John Doe");

            var flight2 = factory.GetFlight("AI-202", "Paris");
            flight2.DisplayDetails("Jane Smith");

            var flight3 = factory.GetFlight("BA-101", "London");
            flight3.DisplayDetails("Alice Johnson");



            Console.WriteLine("\n Thank You. :)");
            Console.WriteLine("Press any key to exit.");
            Console.ReadLine();
        }
    }
}
