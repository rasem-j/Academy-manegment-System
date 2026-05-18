using Academy_Manager_1.Models;
using Academy_Manager_1.Services;
using Newtonsoft.Json.Bson;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Academy_Manager_1.UI
{
    public partial class EnrollmentForm : Form
    {
        private List<Enrollment> _currentEnrollments = new List<Enrollment>();

        private EnrollmentService _enrollmentService;
        private StudentService _studentService;
        private ClassService _classService;
        public EnrollmentForm()
        {
            InitializeComponent();
            _studentService = new StudentService();
            _classService = new ClassService();
            _enrollmentService = new EnrollmentService(_studentService, _classService);
            LoadStudents();
            LoadClasses();
            LoadEnrollments();
        }
        private void LoadStudents()
        {
            cmbStudents.Items.Clear();
            var students = _studentService.GetAll();
            foreach (var student in students)
            {
                cmbStudents.Items.Add(student);
            }
        }

        private void LoadClasses()
        {
            cmbClasses.Items.Clear();
            var classes = _classService.GetAll();
            foreach (var academyClass in classes)
            {
                cmbClasses.Items.Add(academyClass);
            }

        }

        private void LoadEnrollments()
        {
            listEnrollments.Items.Clear();
            var enrollments = _enrollmentService.GetAll();
            _currentEnrollments = enrollments;
            foreach (var enrollment in enrollments)
            {
                try
                {
                    var student = _studentService.GetById(enrollment.StudentId);
                    var academyClass = _classService.GetById(enrollment.ClassId);
                    listEnrollments.Items.Add($"{student.Name} → {academyClass.Name}");
                }
                catch
                {
                    
                }
            }
        }

        private void btnUnenroll_Click(object sender, EventArgs e)
        {
            try
            {
                if (listEnrollments.SelectedIndex == -1)
                {
                    MessageBox.Show("Please select an enrollment to remove.");
                    return;
                }

                var enrollment = _currentEnrollments[listEnrollments.SelectedIndex];
                _enrollmentService.Unenroll(enrollment.Id);
                LoadEnrollments();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnEnroll_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbStudents.SelectedItem == null || cmbClasses.SelectedItem == null)
                {
                    MessageBox.Show("Please select a student and a class.");
                    return;
                }

                var student = (Student)cmbStudents.SelectedItem;
                var academyClass = (AcademyClass)cmbClasses.SelectedItem;
                _enrollmentService.Enroll(student.Id, academyClass.Id);
                LoadEnrollments();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
