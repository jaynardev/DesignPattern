using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Structural_Bridge
{
    public abstract class TravelBooking
    {
        protected IPaymentGateway _paymentGateway;

        public TravelBooking(IPaymentGateway paymentGateway)
        {
            _paymentGateway = paymentGateway;
        }

        public abstract void Book(string details);
    }
}
