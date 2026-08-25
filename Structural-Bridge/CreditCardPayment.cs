using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Structural_Bridge
{
    public class CreditCardPayment : IPaymentGateway
    {
        public void ProcessPayment(string details)
        {
            Console.WriteLine($"Processing credit card payment for {details}");
        }
    }
}
