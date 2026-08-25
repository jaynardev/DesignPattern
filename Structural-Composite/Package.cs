using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Structural_Composite
{
    internal class Package : ITravelComponent
    {
        private IList<ITravelComponent> _travelComponents = new List<ITravelComponent>();
        public string PackageName { get; set; } 

        public double Cost { get; }

        internal Package(string package)
        {
            PackageName = package; 
        }

        public void AddTravelComponent(ITravelComponent travelComponent)
        {
            _travelComponents.Add(travelComponent);
        }

        public void RemoveTravelComponent(ITravelComponent travelComponent)
        {
            _travelComponents.Remove(travelComponent);
        }


        public void DisplayDetails()
        {
            Console.WriteLine($"Travel Package: {PackageName}");
            foreach (var component in _travelComponents)
            {
                component.DisplayDetails();
            }
        }

        public double GetCost()
        {
            Cost = 0;
            foreach (ITravelComponent travelComponent in _travelComponents)
            {
                Cost += travelComponent.GetCost();
            }
            return Cost;
        }
    }
}
