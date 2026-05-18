namespace Academy_Manager_1.UI
{
    partial class MainForm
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
            btnStudents = new Button();
            btnClasses = new Button();
            btnEnrollments = new Button();
            SuspendLayout();
            // 
            // btnStudents
            // 
            btnStudents.Location = new Point(291, 100);
            btnStudents.Name = "btnStudents";
            btnStudents.Size = new Size(200, 60);
            btnStudents.TabIndex = 0;
            btnStudents.Text = "Manage Students";
            btnStudents.UseVisualStyleBackColor = true;
            btnStudents.Click += button1_Click;
            // 
            // btnClasses
            // 
            btnClasses.Location = new Point(291, 202);
            btnClasses.Name = "btnClasses";
            btnClasses.Size = new Size(200, 60);
            btnClasses.TabIndex = 1;
            btnClasses.Text = "Manage Classes";
            btnClasses.UseVisualStyleBackColor = true;
            btnClasses.Click += button2_Click;
            // 
            // btnEnrollments
            // 
            btnEnrollments.Location = new Point(291, 303);
            btnEnrollments.Name = "btnEnrollments";
            btnEnrollments.Size = new Size(200, 60);
            btnEnrollments.TabIndex = 2;
            btnEnrollments.Text = "Manage Enrollments";
            btnEnrollments.UseVisualStyleBackColor = true;
            btnEnrollments.Click += btnEnrollments_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(826, 553);
            Controls.Add(btnEnrollments);
            Controls.Add(btnClasses);
            Controls.Add(btnStudents);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Academy Manager";
            ResumeLayout(false);
        }

        #endregion

        private Button btnStudents;
        private Button btnClasses;
        private Button btnEnrollments;
    }
}