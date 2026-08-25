using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Structural_Facade
{
     public class CarRentalBooking
    {
        public void  RentCar(string details)
        {
            Console.WriteLine($"Car Rented: {details}");
        }
    }
}
