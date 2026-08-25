using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Structural_Bridge
{
    public class FlightBooking : TravelBooking
    {
        public FlightBooking(IPaymentGateway paymentGateway) : base(paymentGateway) { }

        public override void Book(string details)
        {
            Console.WriteLine($"Booking flight for {details}");
            _paymentGateway.ProcessPayment(details);
        }
    }
}