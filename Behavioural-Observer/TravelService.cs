using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Behavioural_Observer
{
    internal class TravelService : ISubject
    {
        private List<IObserver> _observers = new List<IObserver>();
        private string _availability;

        public string Availability
        {
            get { return _availability; }
            set
            {
                _availability = value;
                NotifyObservers();
            }
        }

        public void RegisterObserver(IObserver observer)
        {
            _observers.Add(observer);
        }

        public void RemoveObserver(IObserver observer)
        {
            _observers.Remove(observer);
        }

        public void NotifyObservers()
        {
            foreach (var observer in _observers)
            {
                observer.Update(_availability);
            }
        }
    }
}
