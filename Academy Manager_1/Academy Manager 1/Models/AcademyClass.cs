using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Academy_Manager_1.Models
{

    
    public enum Discipline
    {
        Taekwondo,
        Kickboxing
    }
    public class AcademyClass{

        private string _id;
        private string _name;
        private Discipline _discipline;
        private string _schedule;
        private int _maxCapacity;

        public string Id { get{ return _id; } }
        public string Name { get{ return _name; } set{  _name = value; }  }
        public Discipline Discipline { get{ return _discipline; } set{  _discipline = value; }  }
        public string Schedule { get{ return _schedule; } set{ _schedule = value; }   }
        public int MaxCapacity { get { return _maxCapacity; } set{ _maxCapacity = value; }  }

        public AcademyClass( string name, Discipline discipline, string schedule, int maxCapacity)    
        {
            
            _id = Guid.NewGuid().ToString();
            _name = name;
            _discipline = discipline;
            _schedule = schedule;
            _maxCapacity = maxCapacity;
        }
        public override string ToString()
        {
            return $"{_name} | {_discipline} | {_schedule} | Capacity: {_maxCapacity}";
        }
    }

    }
