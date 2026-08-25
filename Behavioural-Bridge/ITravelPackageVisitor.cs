using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Behavioural_Bridge
{
    // Visitor Interface
     public interface ITravelPackageVisitor
    {
        void Visit(Flight flight);
        void Visit(Hotel hotel);
        void Visit(CarRental carRental);
    }
}
