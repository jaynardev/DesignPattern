using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Structural_Flyweight
{
    public class FlightFactory
    {
        private Dictionary<string, IFlight> _flights = new Dictionary<string, IFlight>();

        public IFlight GetFlight(string flightNumber, string destination)
        {
            string key = $"{flightNumber}-{destination}";
            if (!_flights.ContainsKey(key))
            {
                _flights[key] = new Flight(flightNumber, destination);
            }
            return _flights[key];
        }
    }
}
