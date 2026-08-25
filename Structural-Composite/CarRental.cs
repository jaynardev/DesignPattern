using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Structural_Composite
{
    internal class CarRental : ITravelComponent
    {
        public string Cartype { get; set; }
        public double Cost { get; set; }

        internal CarRental(string carType, double cost)
        {
            Cartype = carType;
            Cost = cost;
        }

        public void DisplayDetails()
        {
            Console.WriteLine($"Car: {Cartype}, Cost: {Cost}");
        }

        public double GetCost()
        {
            return Cost;
        }
    }
}
