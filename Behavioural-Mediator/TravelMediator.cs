using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Behavioural_Mediator
{
    //Create the Concrete Mediator Class:
    public class TravelMediator : ITravelMediator
    {
        private List<ITravelService> _services = new List<ITravelService>();

        public void RegisterService(ITravelService service)
        {
            if (!_services.Contains(service))
            {
                _services.Add(service);
                service.SetMediator(this);
            }
        }

        public void Notify(string message, ITravelService service)
        {
            foreach (var s in _services)
            {
                if (s != service)
                {
                    s.Receive(message);
                }
            }
        }
    }
}
