using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Behavioural_Command
{
    internal class BookCarRentalCommand : ICommand
    {
        private readonly TravelBookingSystem _travelBookingSystem;
        private readonly string _details;

        public BookCarRentalCommand(TravelBookingSystem travelBookingSystem, string details)
        {
            _travelBookingSystem = travelBookingSystem;
            _details = details;
        }

        public void Execute()
        {
            _travelBookingSystem.BookCarRental(_details);
        }
    }
}
