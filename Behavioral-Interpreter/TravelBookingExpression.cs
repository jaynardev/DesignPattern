using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Behavioral_Interpreter
{
    internal class TravelBookingExpression : IExpression
    {
        private List<IExpression> _expressions;

        public TravelBookingExpression()
        {
            _expressions = new List<IExpression>
        {
            new BookFlightExpression(),
            new BookHotelExpression(),
            new BookCarRentalExpression()
        };
        }

        public void Interpret(TravelContext context)
        {
            foreach (var expression in _expressions)
            {
                expression.Interpret(context);
                if (!string.IsNullOrEmpty(context.Result))
                {
                    break;
                }
            }

            if (string.IsNullOrEmpty(context.Result))
            {
                context.Result = "Invalid command.";
            }
        }
    }

}
