using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Creational_Prototype
{
    public interface IPrototype<T>
    {
        T Clone();
    }
}
