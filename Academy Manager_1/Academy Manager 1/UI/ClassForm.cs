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
    public partial class ClassForm : Form
    {

        private ClassService _classService;

        private void listClasses_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ClassesList.SelectedItem == null) return;

            var academyClass = (AcademyClass)ClassesList.SelectedItem;
            txtName.Text = academyClass.Name;
            txtSchedule.Text = academyClass.Schedule;
            nudCapacity.Value = academyClass.MaxCapacity;
            cmbDiscipline.SelectedItem = academyClass.Discipline;
        }
        private void ClearFields()
        {
            txtSchedule.Text = "";
            nudCapacity.Value = 0;
        }


        public ClassForm()
        {
            InitializeComponent();
            _classService = new ClassService();
            LoadClasses();
            LoadDisciplines();
        }
        private void LoadClasses()
        {
            ClassesList.Items.Clear();
            var classes = _classService.GetAll();
            foreach (var academyClass in classes)
            {
                ClassesList.Items.Add(academyClass);
            }
        }
        private void LoadDisciplines()
        {
            cmbDiscipline.Items.Clear();
            cmbDiscipline.Items.Add(Discipline.Taekwondo);
            cmbDiscipline.Items.Add(Discipline.Kickboxing);
            cmbDiscipline.SelectedIndex = 0;
        }






        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (ClassesList.SelectedItem == null)
                {
                    MessageBox.Show("Please select a class to delete.");
                    return; // ← stops here if nothing selected
                }

                var academyClass = (AcademyClass)ClassesList.SelectedItem;
                _classService.Delete(academyClass.Id);
                LoadClasses();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void cmbDiscipline_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        private void button3_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                var academyClass = (AcademyClass)ClassesList.SelectedItem;
                _classService.Update(
                    academyClass.Id,
                    txtName.Text,
                    (Discipline)cmbDiscipline.SelectedItem,
                    txtSchedule.Text,
                    (int)nudCapacity.Value
                );
                LoadClasses();
                ClearFields();
                if (ClassesList.SelectedItem == null)
                {
                    MessageBox.Show("Please select a class to update.");
                    return;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }


        private void txtName_TextChanged(object sender, EventArgs e)
        {

        }

        private void nudCapacity_ValueChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnAdd_Click_1(object sender, EventArgs e)
        {
            try
            {
                var academyClass = new AcademyClass(
                    txtName.Text,
                    (Discipline)cmbDiscipline.SelectedItem,
                             txtSchedule.Text,
                     (int)nudCapacity.Value
);
                _classService.Add(academyClass);
                LoadClasses();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void ClassesList_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }

}
