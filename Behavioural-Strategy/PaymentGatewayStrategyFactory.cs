using Behavioural_Strategy.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Behavioural_Strategy
{
    public class PaymentGatewayStrategyFactory
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly IAgentConfigurationService _agentConfigurationService;

        public PaymentGatewayStrategyFactory(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }
        public IPaymentGatewayStrategy GetPaymentGatewayStrategy(string agentId)
        {
            var agentConfig = _agentConfigurationService.GetAgentConfiguration(agentId);
            return agentConfig.PaymentGateway switch
            {
                "PayPal" => _serviceProvider.GetService<PayPalPaymentGateway>(),
                "Stripe" => _serviceProvider.GetService<StripePaymentGateway>(),
                _ => throw new ArgumentException("Invalid payment gateway", nameof(agentConfig.PaymentGateway))
            };
        }
    }
}
