using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace Academy_Manager_1.Models
{
    public abstract class Person
    {

        
        private string _name;
        private DateTime _birthDate;
        private string _phoneNumber;
        private string _id;



        public string Id { get { return _id; } }
        public string Name { get { return _name; } }
        public string PhoneNumber { get { return _phoneNumber; } set { _phoneNumber = value; } }
        public DateTime BirthDate { get { return _birthDate; } }



       
        public Person(string name, string phoneNumber, DateTime birthDate)
        {
            _id = Guid.NewGuid().ToString();
            _name = name;
            _birthDate = birthDate;
            _phoneNumber = phoneNumber;

        }

        public abstract string GetDetails();

        
        public override string ToString() => _name;






    }
}
