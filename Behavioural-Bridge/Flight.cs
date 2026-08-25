using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Behavioural_Bridge
{
    // Concrete Elements
    public class Flight : ITravelPackage
    {
        public string FlightNumber { get; set; }
        public double Price { get; set; }
        public void Accept(ITravelPackageVisitor visitor)
        {
            visitor.Visit(this);
        }
    }
}
