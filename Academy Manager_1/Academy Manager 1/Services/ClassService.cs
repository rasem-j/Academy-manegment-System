using Academy_Manager_1.Exceptions;
using Academy_Manager_1.Models;
using Academy_Manager_1.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Academy_Manager_1.Services
{
    public class ClassService
    {
        private List<AcademyClass> _classes;
        private JsonRepository<AcademyClass> _repository;



        public ClassService()
        {

            string path = Path.Combine(
    Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
    "AcademyData"
);
            Directory.CreateDirectory(path);

            _repository = new JsonRepository<AcademyClass>(Path.Combine(path, "classes.json"));
            _classes = _repository.LoadAll();
        }
        public List<AcademyClass> GetAll()
        {
            return _classes;
        }


        public AcademyClass GetById(string id)
        {
            var classes = _classes.FirstOrDefault(s => s.Id == id);

            if (classes == null)
                throw new ClassNotFoundException(id);

            return classes;
        }


        public void Add(AcademyClass academyClass)
        {
            _classes.Add(academyClass);
            _repository.SaveAll(_classes);


        }

        public void Delete(string id)
        {
            var classes = GetById(id);
            _classes.Remove(classes);
            _repository.SaveAll(_classes);

        }

        public void Update(string id, string name, Discipline discipline, string schedule, int maxCapacity)
        {
            var classes = GetById(id);
            classes.Name = name;
            classes.Discipline = discipline;
            classes.Schedule = schedule;
            classes.MaxCapacity = maxCapacity;
            _repository.SaveAll(_classes);
        }
    }
}
