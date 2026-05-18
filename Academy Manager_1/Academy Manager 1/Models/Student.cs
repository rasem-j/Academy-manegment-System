using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Academy_Manager_1.Models
{
    public class Student : Person
    {
        private string _beltLevel;
        private DateTime _enrollmentDate;
        private Discipline _discipline; // Taekwondo or Kickboxing

        public string BeltLevel { get { return _beltLevel; } set { _beltLevel = value; } }
        public DateTime EnrollmentDate { get { return _enrollmentDate; } }
        public Discipline Discipline { get { return _discipline; } set { _discipline = value; } }

        public Student(string name, string phoneNumber,DateTime birthDate, Discipline discipline)
            : base(name, phoneNumber, birthDate)
        {
            _beltLevel = "White"; // default starting belt
            _enrollmentDate = DateTime.Now;
            _discipline = discipline;
        }


        public override string GetDetails()
        {
            return $"Student: {Name} | {Discipline} | Belt: {BeltLevel} | Enrolled: {EnrollmentDate:dd/MM/yyyy}";
        }

        public override string ToString()
        {
            return $"{Name} | {Discipline} | Belt: {BeltLevel} | Phone: {PhoneNumber}";
        }
    }
}
+