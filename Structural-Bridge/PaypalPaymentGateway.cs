using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Structural_Bridge
{
    public class PayPalPayment : IPaymentGateway
    {
        public void ProcessPayment(string details)
        {
            Console.WriteLine($"Processing PayPal payment for {details}");
        }
    }
}
