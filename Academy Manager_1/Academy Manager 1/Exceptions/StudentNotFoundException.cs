using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Academy_Manager_1.Exceptions
{
    public class StudentNotFoundException : Exception
    {
        public StudentNotFoundException(string id)
            : base($"Student with ID {id} was not found.") { }
    }
}
