using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Structural_Composite
{
    internal class Hotel : ITravelComponent
    {
        public string HotelName { get; set; }
        public double Cost { get; set; }

        internal Hotel(string hotelName, double cost)
        {
            HotelName = hotelName;
            Cost = cost;
        }

        public void DisplayDetails()
        {
            Console.WriteLine($"Hotel: {HotelName}, Cost: {Cost}");
        }

        public double GetCost()
        {
            return Cost;
        }
    }
}
