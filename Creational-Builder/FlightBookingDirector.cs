using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Creational_Builder
{
    internal class FlightBookingDirector
    {
        private FlightBookingBuilder _flightBookingBuilder;

        public FlightBookingDirector(FlightBookingBuilder flightBookingBuilder)
        {
            _flightBookingBuilder = flightBookingBuilder;
        }

        public FlightBooking Construct(string provider, int fare, int markup, List<string> featues)
        {
            var flightBooking = _flightBookingBuilder
           .SetProvider(provider)
           .SetFare(fare)
           .SetFareMarkup(markup)
           .AddBlacklistedAirline("Airline X");

            foreach (var feature in featues)
            {
                flightBooking.AddFeature(feature);
            }

            return flightBooking.Build();

        }
    }
}
