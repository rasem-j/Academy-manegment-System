namespace Academy_Manager_1.UI
{
    partial class EnrollmentForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            cmbStudents = new ComboBox();
            cmbClasses = new ComboBox();
            btnEnroll = new Button();
            btnUnenroll = new Button();
            listEnrollments = new ListBox();
            btnBack = new Button();
            SuspendLayout();
            // 
            // cmbStudents
            // 
            cmbStudents.FormattingEnabled = true;
            cmbStudents.Location = new Point(291, 12);
            cmbStudents.Name = "cmbStudents";
            cmbStudents.Size = new Size(204, 28);
            cmbStudents.TabIndex = 0;
            cmbStudents.Text = "select a student";
            // 
            // cmbClasses
            // 
            cmbClasses.FormattingEnabled = true;
            cmbClasses.Location = new Point(291, 76);
            cmbClasses.Name = "cmbClasses";
            cmbClasses.Size = new Size(204, 28);
            cmbClasses.TabIndex = 1;
            cmbClasses.Text = "select a class";
            // 
            // btnEnroll
            // 
            btnEnroll.Location = new Point(42, 147);
            btnEnroll.Name = "btnEnroll";
            btnEnroll.Size = new Size(277, 95);
            btnEnroll.TabIndex = 2;
            btnEnroll.Text = "enroll student";
            btnEnroll.UseVisualStyleBackColor = true;
            btnEnroll.Click += btnEnroll_Click;
            // 
            // btnUnenroll
            // 
            btnUnenroll.Location = new Point(360, 147);
            btnUnenroll.Name = "btnUnenroll";
            btnUnenroll.Size = new Size(267, 95);
            btnUnenroll.TabIndex = 3;
            btnUnenroll.Text = "unenroll student";
            btnUnenroll.UseVisualStyleBackColor = true;
            btnUnenroll.Click += btnUnenroll_Click;
            // 
            // listEnrollments
            // 
            listEnrollments.FormattingEnabled = true;
            listEnrollments.Location = new Point(28, 266);
            listEnrollments.Name = "listEnrollments";
            listEnrollments.Size = new Size(722, 144);
            listEnrollments.TabIndex = 4;
            // 
            // btnBack
            // 
            btnBack.Location = new Point(22, 9);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(94, 29);
            btnBack.TabIndex = 5;
            btnBack.Text = "← Back";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;
            // 
            // EnrollmentForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnBack);
            Controls.Add(listEnrollments);
            Controls.Add(btnUnenroll);
            Controls.Add(btnEnroll);
            Controls.Add(cmbClasses);
            Controls.Add(cmbStudents);
            Name = "EnrollmentForm";
            Text = "EnrollmentForm";
            ResumeLayout(false);
        }

        #endregion

        private ComboBox cmbStudents;
        private ComboBox cmbClasses;
        private Button btnEnroll;
        private Button btnUnenroll;
        private ListBox listEnrollments;
        private Button btnBack;
    }
}