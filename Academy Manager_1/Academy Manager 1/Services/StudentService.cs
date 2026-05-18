using Academy_Manager_1.Exceptions;
using Academy_Manager_1.Models;
using Academy_Manager_1.Repositories;
using Newtonsoft.Json.Bson;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Academy_Manager_1.Services
{


  
    public class StudentService
    {
        private List<Student> _students;
        private JsonRepository<Student> _repository;



        public StudentService()
        {
            string path = Path.Combine(
    Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
    "AcademyData"
);
            Directory.CreateDirectory(path);

            _repository = new JsonRepository<Student>(Path.Combine(path, "students.json"));
            _students = _repository.LoadAll();

        }
        public List<Student> GetAll()
        {
            return _students;
        }


        public Student GetById(string id)
        {
            var student = _students.FirstOrDefault(s => s.Id == id);

            if (student == null)
                throw new StudentNotFoundException(id);

            return student;
        }


        public void Add(Student student)
        {
            _students.Add(student);
            _repository.SaveAll(_students);


        }

        public void Delete(string id)
        {
            var student = GetById(id);
            _students.Remove(student);
            _repository.SaveAll(_students);

        }

        public void Update(string id, string phoneNumber, Discipline discipline, string beltLevel)
        {
            var student = GetById(id);
            student.PhoneNumber = phoneNumber;
            student.Discipline = discipline;
            student.BeltLevel = beltLevel;
            _repository.SaveAll(_students);
        }
    }
}

