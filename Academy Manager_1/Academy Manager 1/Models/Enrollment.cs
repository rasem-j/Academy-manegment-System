using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Academy_Manager_1.Models
{
    public class Enrollment
    {
        private string _id;
        private string _studentId;
        private string _classId;
        private DateTime _enrollmentDate;



        public string Id { get { return _id; } }
        public string StudentId { get { return _studentId; } }
        public string ClassId { get { return _classId; } }

        public DateTime EnrollmentDate {  get { return _enrollmentDate; }}


        public Enrollment(string studentId,string classId)
        {
            _id = Guid.NewGuid().ToString();
            _studentId = studentId;
            _classId = classId;
            _enrollmentDate = DateTime.Now;
        }
    }
}
