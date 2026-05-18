using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Academy_Manager_1.Exceptions
{
    
        public class ClassNotFoundException : Exception
        {
            public ClassNotFoundException(string id)
                : base($"Class with ID {id} was not found.") { }
        }
    }


