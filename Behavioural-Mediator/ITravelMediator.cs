using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Behavioural_Mediator
{

    //Define the Mediator Interface
    public interface ITravelMediator
    {
        void RegisterService(ITravelService service);
        void Notify(string message, ITravelService service);
    }
}
