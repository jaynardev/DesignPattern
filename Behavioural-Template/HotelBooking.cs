using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Behavioural_Template
{
    internal class HotelBooking : TravelBooking
    {
        protected override void Search()
        {
            Console.WriteLine("Searching for available hotels");
        }

        protected override void Select()
        {
            Console.WriteLine("Selecting a hotel");
        }

        protected override void Pay()
        {
            Console.WriteLine("Paying for the hotel");
        }

        protected override void Confirm()
        {
            Console.WriteLine("Confirming the hotel booking");
        }
    }
}