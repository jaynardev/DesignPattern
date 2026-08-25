using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Behavioural_Bridge
{
    public abstract class ITravelPackage
    {
         public abstract void Accept(ITravelPackageVisitor visitor);
    }
}
