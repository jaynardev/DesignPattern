using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Creational_AbstractFactory
{
    internal class AmadeousFlightFare: IFlightFare
    {
        public string GetFareDetails()
        {
            return "This is Amadeous Flight Fare.";
        }
    }
}
