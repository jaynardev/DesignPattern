namespace Structural_Proxy
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Welcome to Structural Design Pattern.");
            Console.BackgroundColor = ConsoleColor.Red;
            Console.WriteLine("Proxy Design Pattern can be used to manage access to GDS services, adding caching to improve performance and reduce redundant calls. You can extend this pattern to include other functionalities like logging, access control, or even switching between different GDS services based on availability.");
            Console.WriteLine("=> Proxy Design Pattern");
            Console.ResetColor();

            IGDSService gdsService = new GDSServiceProxy();

            // Fetch flight data for the first time (from real GDS service)
            Console.WriteLine(gdsService.FetchFlightData("NYC to LAX"));

            // Fetch flight data again (from cache)
            Console.WriteLine(gdsService.FetchFlightData("NYC to LAX"));

            // Fetch flight data for a different request (from real GDS service)
            Console.WriteLine(gdsService.FetchFlightData("NYC to SFO"));


            Console.WriteLine("\n Thank You. :)");
            Console.WriteLine("Press any key to exit.");
            Console.ReadLine();
        }
    }
}
