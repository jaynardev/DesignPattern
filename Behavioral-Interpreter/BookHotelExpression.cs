using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Behavioral_Interpreter
{
    internal class BookHotelExpression : IExpression
    {
        public void Interpret(TravelContext context)
        {
            if (context.Command.Contains("book hotel"))
            {
                context.Result = "Hotel booked successfully.";
            }
        }
    }
}
