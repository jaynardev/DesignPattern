using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Structural_Proxy
{
    internal interface IGDSService
    {
        string FetchFlightData(string request);
    }
}
