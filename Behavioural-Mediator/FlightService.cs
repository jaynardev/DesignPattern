using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Behavioural_Mediator
{
    //Create Concrete Service Classes
    public class FlightService : ITravelService
    {
        private ITravelMediator _mediator;

        public void SetMediator(ITravelMediator mediator)
        {
            _mediator = mediator;
        }

        public void Send(string message)
        {
            Console.WriteLine($"FlightService sends: {message}");
            _mediator.Notify(message, this);
        }

        public void Receive(string message)
        {
            Console.WriteLine($"FlightService receives: {message}");
        }
    }
}
