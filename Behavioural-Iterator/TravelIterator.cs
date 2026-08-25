using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Behavioural_Iterator
{
    //Create the Concrete Iterator Class:
    public class TravelIterator : IIterator
    {
        private List<object> _items;
        private int _position = 0;

        public TravelIterator(List<object> items)
        {
            _items = items;
        }

        public bool HasNext()
        {
            return _position < _items.Count;
        }

        public object Next()
        {
            if (!HasNext())
            {
                return null;
            }
            return _items[_position++];
        }
    }
}
