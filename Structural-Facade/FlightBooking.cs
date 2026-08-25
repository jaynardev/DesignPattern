using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Structural_Facade
{
    public class FlightBooking
    {
        public void BookFlight(string details)
        {
            Console.WriteLine($"Flight booked: {details}");
        }
    }

}
