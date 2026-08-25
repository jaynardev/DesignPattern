using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Creational_Prototype
{
    public class Flight : BaseEntity, IPrototype<Flight>
    {
        public string Airline { get; set; }
        public string FlightNumber { get; set; }
        public DateTime DepartureTime { get; set; }
        public DateTime ArrivalTime { get; set; }
        public decimal Price { get; set; }

        public Flight Clone()
        {
            return (Flight)this.MemberwiseClone();
        }
    }
}
