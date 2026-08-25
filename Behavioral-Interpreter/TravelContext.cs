using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Behavioral_Interpreter
{
    internal class TravelContext
    {
        public string Command { get; set; }
        public string Result { get; set; }

        public TravelContext(string command)
        {
            Command = command;
        }
    }

}
