using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Creational_AbstractFactory
{
    internal class AmadeousFlightBookingFactory: IFlightBookingFactory
    {
        public IFlightFare CreateFlightFare()
        {
            return new AmadeousFlightFare();
        }
    }
}
