using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Structural_Composite
{
    internal class Flight: ITravelComponent
    {
        public string FlightNumber { get; set; }
        public double Cost { get; set; }

        internal Flight(string flightNumber, double cost)
        {
            FlightNumber = flightNumber;
            Cost = cost;
        }

        public void DisplayDetails()
        {
            Console.WriteLine($"Flight: {FlightNumber}, Cost: {Cost}");
        }

        public double GetCost()
        {
            return Cost;
        }

    }
}
