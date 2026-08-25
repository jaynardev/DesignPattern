using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Creational_Factory
{
    internal static class BookingServiceFactory
    {
       public   enum   ServiceType
        {
            Hotel,
            Flight,
            Rail
        }

        public static IBookingService GetBookingService(ServiceType serviceType)
        {
            switch (serviceType)
            {
                case ServiceType.Hotel:
                    return new HotelBookingService();
                case ServiceType.Flight:
                    return new FlightBookingService();
                case ServiceType.Rail:
                    return new RailBookingService();
                default:
                    throw new ArgumentException("Invalid service type");
            }
        }
    }
}
