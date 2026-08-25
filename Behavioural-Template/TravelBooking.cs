using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Behavioural_Template
{
    internal  abstract class TravelBooking
    {
        // Template method
        public void Book()
        {
            Search();
            Select();
            Pay();
            Confirm();
        }

        protected abstract void Search();
        protected abstract void Select();
        protected abstract void Pay();
        protected abstract void Confirm();
    }
}
