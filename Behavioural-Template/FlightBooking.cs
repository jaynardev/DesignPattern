using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Behavioural_Template
{
    internal class FlightBooking: TravelBooking
    {
        protected override void Search()
        {
            Console.WriteLine("Searching for available flights");
        }

        protected override void Select()
        {
            Console.WriteLine("Selecting a flight");
        }

        protected override void Pay()
        {
            Console.WriteLine("Paying for the flight");
        }

        protected override void Confirm()
        {
            Console.WriteLine("Confirming the flight booking");
        }
    }
}
