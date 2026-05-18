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
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }
        private void button1_Click(object sender, EventArgs e)
        {
            var form = new StudentForm();
            form.Show();
        }
        private void button2_Click(object sender, EventArgs e)
        {
            var form = new ClassForm();
            form.Show();

        }

        private void btnEnrollments_Click(object sender, EventArgs e)
        {
            var form = new EnrollmentForm();
            form.Show();
        }
    }
}
