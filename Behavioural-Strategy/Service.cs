using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Behavioural_Strategy
{
    public interface IAgentConfigurationService
    {
        AgentConfiguration GetAgentConfiguration(string agentId);
    }

    public class AgentConfigurationService : IAgentConfigurationService
    {
        // This could be replaced with a database call or other data source
        public AgentConfiguration GetAgentConfiguration(string agentId)
        {
            // Example configuration
            return new AgentConfiguration
            {
                AgentId = agentId,
                PaymentGateway = agentId == "Agent1" ? "PayPal" : "Stripe"
            };
        }
    }

    public class AgentConfiguration
    {
        public string AgentId { get; set; }
        public string PaymentGateway { get; set; }
    }
}
