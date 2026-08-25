using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Behavioral_Interpreter
{
    internal class BookCarRentalExpression : IExpression
    {
        public void Interpret(TravelContext context)
        {
            if (context.Command.Contains("book car rental"))
            {
                context.Result = "Car rental booked successfully.";
            }
        }
    }
}
