using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Behavioural_Bridge
{
    // Concrete Elements
    public class Hotel : ITravelPackage
    {
        public string HotelName { get; set; }
        public double PricePerNight { get; set; }
        public int Nights { get; set; }
        public void Accept(ITravelPackageVisitor visitor)
        {
            visitor.Visit(this);
        }
    }
}
