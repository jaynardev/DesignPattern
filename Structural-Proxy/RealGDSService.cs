using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Structural_Proxy
{
    internal class RealGDSService : IGDSService
    {
        public string FetchFlightData(string request)
        {
            // Simulate fetching data from a GDS service
            return $"Flight data for {request} from GDS";
        }
    }
}
