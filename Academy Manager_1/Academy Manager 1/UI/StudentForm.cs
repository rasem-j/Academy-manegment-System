using Academy_Manager_1.Models;
using Academy_Manager_1.Services;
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
    public partial class StudentForm : Form
    {

        private void lstStudents_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstStudents.SelectedItem == null) return;

            var student = (Student)lstStudents.SelectedItem;
            txtName.Text = student.Name;
            txtPhone.Text = student.PhoneNumber;
            txtBeltLevel.Text = student.BeltLevel;
            dtpBirthDate.Value = student.BirthDate;
            cmbDiscipline.SelectedItem = student.Discipline;
        }
        private void ClearFields()
        {
            txtName.Text = "";
            txtPhone.Text = "";
            txtBeltLevel.Text = "";
            dtpBirthDate.Value = DateTime.Now;
            cmbDiscipline.SelectedIndex = 0;
        }

        private StudentService _studentService;
        public StudentForm()
        {
            InitializeComponent();
            _studentService = new StudentService();
            LoadStudents();
            LoadDisciplines();
        }
        private void LoadStudents()
        {
            lstStudents.Items.Clear();
            var students = _studentService.GetAll();
            foreach (var student in students)
            {
                lstStudents.Items.Add(student);
            }
        }
        private void LoadDisciplines()
        {
            cmbDiscipline.Items.Clear();
            cmbDiscipline.Items.Add(Discipline.Taekwondo);
            cmbDiscipline.Items.Add(Discipline.Kickboxing);
            cmbDiscipline.SelectedIndex = 0;
        }



        private void btnAdd_Click(object sender, EventArgs e)
        {

            try
            {
                var student = new Student(
                    txtName.Text,
                    txtPhone.Text,
                    dtpBirthDate.Value,
                    (Discipline)cmbDiscipline.SelectedItem
                );
                _studentService.Add(student);
                LoadStudents();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }


        private void btnDelete_Click(object sender, EventArgs e)
        {
            
        }

        private void cmbDiscipline_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                if (lstStudents.SelectedItem == null)
                {
                    MessageBox.Show("Please select a student to delete.");
                    return;
                }

                var student = (Student)lstStudents.SelectedItem;
                _studentService.Delete(student.Id);
                LoadStudents();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (lstStudents.SelectedItem == null)
                {
                    MessageBox.Show("Please select a student to update.");
                    return;
                }

                var student = (Student)lstStudents.SelectedItem;
                _studentService.Update(
                    student.Id,
                    txtPhone.Text,
                    (Discipline)cmbDiscipline.SelectedItem,
                    txtBeltLevel.Text
                );
                LoadStudents();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void txtName_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

