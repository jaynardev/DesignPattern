using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Behavioural_Template
{
    internal class CarRentalBooking : TravelBooking
    {
        protected override void Search()
        {
            Console.WriteLine("Searching for available cars");
        }

        protected override void Select()
        {
            Console.WriteLine("Selecting a car");
        }

        protected override void Pay()
        {
            Console.WriteLine("Paying for the car");
        }

        protected override void Confirm()
        {
            Console.WriteLine("Confirming the car booking");
        }
    }
}
