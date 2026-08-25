using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Creational_Factory
{
    internal sealed class  HotelBookingService: IBookingService
    {
        public void GetPrice()
        {
            Console.WriteLine("This is Hotel Bokking Service.");
        }
    }
}
