using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Behavioral_Interpreter
{
    internal class BookFlightExpression : IExpression
    {
        public void Interpret(TravelContext context)
        {
            if (context.Command.Contains("book flight"))
            {
                context.Result = "Flight booked successfully.";
            }
        }
    }
}
