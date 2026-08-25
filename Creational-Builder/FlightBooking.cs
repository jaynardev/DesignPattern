using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Creational_Builder
{
    internal class FlightBooking
    {
        public string Provider { get; set; }
        public decimal Fare { get; set; }
        public List<string> BlacklistedAirlines { get; set; }
        public decimal FareMarkup { get; set; }
        public List<string> Features { get; set; }

        public FlightBooking()
        {
            BlacklistedAirlines = new List<string>();
            Features = new List<string>();
        }

        public override string ToString()
        {
            return $"Provider: {Provider}, Fare: {Fare:C}, Fare Markup: {FareMarkup:C}, Features: {string.Join(", ", Features)}, Blacklist: {string.Join(", ", BlacklistedAirlines)}";
        }
    }
}
