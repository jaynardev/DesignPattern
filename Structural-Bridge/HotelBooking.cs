using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Structural_Bridge
{
    public class HotelBooking: TravelBooking
    {
        
        public HotelBooking(IPaymentGateway paymentGateway): base(paymentGateway)
        {
            _paymentGateway = paymentGateway;
        }

        public override void Book(string details)
        {
            Console.WriteLine($"Booking hotel for {details}");
            _paymentGateway.ProcessPayment(details);
        }
    }
}
