using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Behavioural_Iterator
{
    //Define the Aggregate Interface
    public interface IAggregate
    {
        IIterator CreateIterator();
    }
}
