using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Behavioural_Bridge
{
    public class CostVisitor: ITravelPackageVisitor
    {
        public double TotalCost { get; private set; } = 0;
        public void Visit(Hotel hotel)
        {
            TotalCost += hotel.PricePerNight * hotel.Nights;
        }

        public void Visit(Flight flight)
        {
            TotalCost += flight.Price ;
        }

        public void Visit(CarRental carRental)
        {
            TotalCost += (carRental.PricePerDay * carRental.Days);
        }

    }
}
