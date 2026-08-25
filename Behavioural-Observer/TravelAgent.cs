using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Behavioural_Observer
{
    internal class TravelAgent : IObserver
    {
        public string Name { get; private set; }

        public TravelAgent(string name)
        {
            Name = name;
        }

        public void Update(string availability)
        {
            Console.WriteLine($"Notification to {Name}: Travel service availability changed to {availability}");
        }
    }
}
