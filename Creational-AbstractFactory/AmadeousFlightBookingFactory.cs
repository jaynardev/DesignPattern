using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Creational_AbstractFactory
{
    internal class TravelPackFlightBookingFactory : IFlightBookingFactory
    {
        public IFlightFare CreateFlightFare()
        {
            return new TravelPackFlightFare();
        }
    }
}
