using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Behavioural_Bridge
{
    // Concrete Elements
    public class CarRental : ITravelPackage
    {
        public string CarModel { get; set; }
        public double PricePerDay { get; set; }
        public int Days { get; set; }
        public override void Accept(ITravelPackageVisitor visitor)
        {
            visitor.Visit(this);
        }
    }
}
