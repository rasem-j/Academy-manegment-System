using Academy_Manager_1.Exceptions;
using Academy_Manager_1.Models;
using Academy_Manager_1.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Academy_Manager_1.Services
{
    public class EnrollmentService
    {
        public List<Enrollment> GetAll()
        {
            return _enrollments;
        }
        private List<Enrollment> _enrollments;
        private JsonRepository<Enrollment> _repository;
        private StudentService _studentService;
        private ClassService _classService;

        public EnrollmentService(StudentService studentService, ClassService classService)
        {

            _studentService = studentService;
            _classService = classService;
            string path = Path.Combine(
    Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
    "AcademyData"
);
            Directory.CreateDirectory(path);

            _repository = new JsonRepository<Enrollment>(Path.Combine(path, "enrollments.json"));
            _enrollments = _repository.LoadAll();

        }


        public void  Enroll(string studentId, string classId)
        {
            var student = _studentService.GetById(studentId);
            var existing = _enrollments.FirstOrDefault(e =>
                e.StudentId == studentId && e.ClassId == classId);
            

            if (existing != null)
                throw new DuplicateEnrollmentException(student.Name);

            var academyClass = _classService.GetById(classId);
            var currentCount = _enrollments.Count(e => e.ClassId == classId);

            if (currentCount >= academyClass.MaxCapacity)
                throw new ClassFullException(academyClass.Name);


            var enrollment = new Enrollment(studentId, classId);
            _enrollments.Add(enrollment);
            _repository.SaveAll(_enrollments);


        }

        public void Unenroll(string enrollmentId)
        {
                
            var enrollments = _enrollments.FirstOrDefault(e =>
                e.Id == enrollmentId);

            if (enrollments == null)
                throw new EnrollmentNotFoundException(enrollmentId);
            _enrollments.Remove(enrollments);
            _repository.SaveAll(_enrollments);
        }

        public List<Enrollment> GetByStudent(string studentId)
        {
     
            return _enrollments.Where(e => e.StudentId == studentId).ToList();

        }

        public List<Enrollment> GetByClass(string classId)
        {


         
            return _enrollments.Where(e => e.ClassId == classId).ToList();


        }


    }
}
