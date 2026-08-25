using System.Windows.Input;

namespace Behavioral_Interpreter
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Welcome to Behavioural Design Pattern.");
            Console.BackgroundColor = ConsoleColor.Red;
            Console.WriteLine("Interpreter Design Pattern can be used to process travel-related commands in a travel application. You can extend this pattern to handle more complex commands and add additional expressions as needed.");
            Console.WriteLine("=> Interpreter Design Pattern");
            Console.ResetColor();

            Console.WriteLine("Enter a command (e.g., 'book flight', 'book hotel', 'book car rental'):");
            string command = Console.ReadLine();

            TravelContext context = new TravelContext(command);
            TravelBookingExpression bookingExpression = new TravelBookingExpression();
            bookingExpression.Interpret(context);

            Console.WriteLine(context.Result);


            Console.WriteLine("\n Thank You. :)");
            Console.WriteLine("Press any key to exit.");
            Console.ReadLine();
        }
    }
}
