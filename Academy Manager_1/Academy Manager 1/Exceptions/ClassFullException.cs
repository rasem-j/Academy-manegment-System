using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Academy_Manager_1.Exceptions
{
    public class ClassFullException : Exception
    {
        public ClassFullException(string Name)
            : base($"The class '{Name}' has reached its maximum capacity.") { }
    }
}
