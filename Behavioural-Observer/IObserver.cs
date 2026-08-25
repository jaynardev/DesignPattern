using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Behavioural_Observer
{
    internal interface IObserver
    {
        public void Update(string status);
    }
}
