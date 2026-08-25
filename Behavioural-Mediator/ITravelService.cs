using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Behavioural_Mediator
{
    //Define the Service Interface:

    public interface ITravelService
    {
        void SetMediator(ITravelMediator mediator);
        void Send(string message);
        void Receive(string message);
    }
}
