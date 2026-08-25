using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Structural_Bridge
{
    public interface IPaymentGateway
    {
        void ProcessPayment(string details);
    }
}
