using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Creational_Builder
{
    internal class FlightBookingBuilder
    {
        private FlightBooking _flightBooking;
        public FlightBookingBuilder()
        {
            _flightBooking = new FlightBooking();
        }

        public FlightBookingBuilder SetProvider(string provider)
        {
            _flightBooking.Provider = provider;
            return this;
        }

        public FlightBookingBuilder SetFare(decimal fare)
        {
            _flightBooking.Fare = fare;
            return this;
        }

        public FlightBookingBuilder AddBlacklistedAirline(string airline)
        {
            _flightBooking.BlacklistedAirlines.Add(airline);
            return this;
        }

        public FlightBookingBuilder SetFareMarkup(decimal markup)
        {
            _flightBooking.FareMarkup = markup;
            return this;
        }

        public FlightBookingBuilder AddFeature(string feature)
        {
            _flightBooking.Features.Add(feature);
            return this;
        }

        public FlightBooking Build()
        {
            return _flightBooking;
        }
    }
}
