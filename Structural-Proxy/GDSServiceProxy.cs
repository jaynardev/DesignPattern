using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Structural_Proxy
{
    internal class GDSServiceProxy : IGDSService
    {
        private RealGDSService _realGDSService;
        private Dictionary<string, string> _cache;

        public GDSServiceProxy()
        {
            _realGDSService = new RealGDSService();
            _cache = new Dictionary<string, string>();
        }

        public string FetchFlightData(string request)
        {
            if (_cache.ContainsKey(request))
            {
                Console.WriteLine("Fetching data from cache...");
                return _cache[request];
            }

            Console.WriteLine("Fetching data from real GDS service...");
            var data = _realGDSService.FetchFlightData(request);
            _cache[request] = data;
            return data;
        }
    }

}
