using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Structural_Flyweight
{
    public class Flight : IFlight
    {
        public string FlightNumber { get; private set; }
        public string Destination { get; private set; }

        public Flight(string flightNumber, string destination)
        {
            FlightNumber = flightNumber;
            Destination = destination;
        }

        public void DisplayDetails(string customerName)
        {
            Console.WriteLine($"Customer: {customerName}, Flight: {FlightNumber}, Destination: {Destination}");
        }
    }
}
