using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Structural_Facade
{
    public class TravelFacade
    {

        private readonly FlightBooking _flightBooking;
        private readonly HotelBooking _hotelBooking;
        private readonly CarRentalBooking _carRental;

        public TravelFacade()
        {_flightBooking= new FlightBooking();
            _hotelBooking = new HotelBooking();
            _carRental = new CarRentalBooking();

        }

        public void BookCompletePackage(string flightDetails, string hotelDetails, string carDetails)
        {
            _flightBooking.BookFlight(flightDetails);
            _hotelBooking.BookHotel(hotelDetails);
            _carRental.RentCar(carDetails);
        }

    }
}
