using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Behavioural_Iterator
{
    //Create the Concrete Aggregate Class
    public class TravelCollection : IAggregate
    {
        private List<object> _items = new List<object>();

        public IIterator CreateIterator()
        {
            return new TravelIterator(_items);
        }

        public void AddItem(object item)
        {
            _items.Add(item);
        }
    }
}
