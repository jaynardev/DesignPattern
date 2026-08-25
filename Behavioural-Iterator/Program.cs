namespace Behavioural_Iterator
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Welcome to Behavioural Design Pattern.");
            Console.BackgroundColor = ConsoleColor.Red;
            Console.WriteLine("The Iterator Design Pattern is useful for providing a way to access the elements of a collection sequentially without exposing its underlying representation. ");
            Console.WriteLine("Iterator Design Pattern can be used to manage collections of travel bookings, allowing you to traverse the collection without exposing its underlying representation.");
            Console.WriteLine("=> Iterator Design Pattern");
            Console.ResetColor();

            TravelCollection travelCollection = new TravelCollection();
            travelCollection.AddItem("Flight to Paris");
            travelCollection.AddItem("Hotel in Paris");
            travelCollection.AddItem("Car rental in Paris");

            IIterator iterator = travelCollection.CreateIterator();

            while (iterator.HasNext())
            {
                var item = iterator.Next();
                Console.WriteLine(item);
            }

            Console.ReadKey();


            Console.WriteLine("\n Thank You. :)");
            Console.WriteLine("Press any key to exit.");
            Console.ReadLine();
        }
    }
}
