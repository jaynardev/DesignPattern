using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Behavioural_Strategy
{
    public interface IPaymentGatewayStrategy
    {
      public Task<PaymentResult> ProcessPaymentAsync(PaymentDetails paymentDetails);
    }
}
