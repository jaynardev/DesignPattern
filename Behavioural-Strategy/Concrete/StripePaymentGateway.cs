using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Behavioural_Strategy.Concrete
{
    public class StripePaymentGateway: IPaymentGatewayStrategy
    {
        public async Task<PaymentResult> ProcessPaymentAsync(PaymentDetails paymentDetails)
        {
            // Implement Stripe payment processing logic here
            await Task.CompletedTask;
            return new PaymentResult { Success = true, TransactionId = "Stripe123" };
        }
    } 
}
