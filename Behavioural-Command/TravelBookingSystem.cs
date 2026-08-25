using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Behavioural_Command
{
    internal class TravelBookingSystem
    {
        public void BookFlight(string details)
        {
            Console.WriteLine($"Flight booked: {details}");
        }

        public void BookHotel(string details)
        {
            Console.WriteLine($"Hotel booked: {details}");
        }

        public void BookCarRental(string details)
        {
            Console.WriteLine($"Car rental booked: {details}");
        }
    }
}
