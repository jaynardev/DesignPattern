using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Behavioural_Command
{
    internal class BookFlightCommand :ICommand
    {
        private readonly TravelBookingSystem _travelBookingSystem;
        private readonly string _details;

        public BookFlightCommand(TravelBookingSystem travelBookingSystem, string details)
        {
            _travelBookingSystem = travelBookingSystem;
            _details = details;
        }

        public void Execute()
        {
            _travelBookingSystem.BookFlight(_details);
        }
    }
}
