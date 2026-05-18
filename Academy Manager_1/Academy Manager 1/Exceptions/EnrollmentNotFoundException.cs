using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Academy_Manager_1.Exceptions
{
    public class EnrollmentNotFoundException : Exception
    {
        public EnrollmentNotFoundException(string id)
            : base($"Enrollment with ID {id} was not found.") { }
    }
}
