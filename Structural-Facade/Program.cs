namespace Structural_Facade
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Welcome to Structural Design Pattern.");
            Console.BackgroundColor = ConsoleColor.Red;
            Console.WriteLine("Facade Design Pattern can simplify interactions with a complex system by providing a unified interface.");
            Console.WriteLine("=> Facade Design Pattern");
            Console.ResetColor();

            TravelFacade travelFacade = new TravelFacade();
            travelFacade.BookCompletePackage("Flight to Paris", "Hotel in Paris", "SUV rental");


            Console.WriteLine("\n Thank You. :)");
            Console.WriteLine("Press any key to exit.");
            Console.ReadLine();
        }
    }
}
