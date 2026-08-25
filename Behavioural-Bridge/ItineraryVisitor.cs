using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Behavioural_Bridge
{
    internal class ItineraryVisitor: ITravelPackageVisitor
    {
        public string Itinerary { get; private set; } = "";
        public void Visit(Hotel hotel)
        {
            Itinerary += $"Hotel: {hotel.HotelName} for {hotel.Nights} nights\n";
        }

        public void Visit(Flight flight)
        {
            Itinerary += $"Flight: {flight.FlightNumber} , Price: {flight.Price}";
        }

        public void Visit(CarRental carRental)
        {
            Itinerary += $"Car Rental: {carRental.CarModel} for {carRental.Days} days\n";
        }
    }
}
