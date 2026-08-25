using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Creational_AbstractFactory
{
    internal class TravelBookingSystem
    {
        private readonly IFlightBookingFactory _flightBookingFactory;

        public TravelBookingSystem(IFlightBookingFactory flightBookingFactory)
        {
            _flightBookingFactory = flightBookingFactory;
        }

        public void BookFlight()
        {
            IFlightFare flightFare = _flightBookingFactory.CreateFlightFare();
            Console.WriteLine(flightFare.GetFareDetails());
        }
    }
}
