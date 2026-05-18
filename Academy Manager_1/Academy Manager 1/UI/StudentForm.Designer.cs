namespace Academy_Manager_1.UI
{
    partial class StudentForm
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
            lstStudents = new ListBox();
            txtName = new TextBox();
            txtPhone = new TextBox();
            dtpBirthDate = new DateTimePicker();
            cmbDiscipline = new ComboBox();
            txtBeltLevel = new TextBox();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDeete = new Button();
            btnClear = new Button();
            btnBack = new Button();
            SuspendLayout();
            // 
            // lstStudents
            // 
            lstStudents.FormattingEnabled = true;
            lstStudents.Location = new Point(114, 12);
            lstStudents.Name = "lstStudents";
            lstStudents.Size = new Size(653, 104);
            lstStudents.TabIndex = 0;
            // 
            // txtName
            // 
            txtName.Location = new Point(291, 136);
            txtName.Name = "txtName";
            txtName.PlaceholderText = "student name";
            txtName.Size = new Size(125, 27);
            txtName.TabIndex = 1;
            txtName.TextChanged += txtName_TextChanged;
            // 
            // txtPhone
            // 
            txtPhone.Location = new Point(291, 169);
            txtPhone.Name = "txtPhone";
            txtPhone.PlaceholderText = "phone number";
            txtPhone.Size = new Size(125, 27);
            txtPhone.TabIndex = 2;
            // 
            // dtpBirthDate
            // 
            dtpBirthDate.Location = new Point(224, 202);
            dtpBirthDate.Name = "dtpBirthDate";
            dtpBirthDate.Size = new Size(250, 27);
            dtpBirthDate.TabIndex = 3;
            // 
            // cmbDiscipline
            // 
            cmbDiscipline.AccessibleName = "Descipline";
            cmbDiscipline.FormattingEnabled = true;
            cmbDiscipline.Location = new Point(274, 252);
            cmbDiscipline.Name = "cmbDiscipline";
            cmbDiscipline.Size = new Size(151, 28);
            cmbDiscipline.TabIndex = 4;
            cmbDiscipline.SelectedIndexChanged += cmbDiscipline_SelectedIndexChanged;
            // 
            // txtBeltLevel
            // 
            txtBeltLevel.Location = new Point(291, 300);
            txtBeltLevel.Name = "txtBeltLevel";
            txtBeltLevel.PlaceholderText = "belt level";
            txtBeltLevel.Size = new Size(125, 27);
            txtBeltLevel.TabIndex = 5;
            // 
            // btnAdd
            // 
            btnAdd.AccessibleName = "Add";
            btnAdd.Location = new Point(81, 377);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(94, 29);
            btnAdd.TabIndex = 6;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(224, 377);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(94, 29);
            btnUpdate.TabIndex = 7;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDeete
            // 
            btnDeete.Location = new Point(366, 377);
            btnDeete.Name = "btnDeete";
            btnDeete.Size = new Size(94, 29);
            btnDeete.TabIndex = 8;
            btnDeete.Text = "Delete";
            btnDeete.UseVisualStyleBackColor = true;
            btnDeete.Click += button3_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(510, 377);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(94, 29);
            btnClear.TabIndex = 9;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            // 
            // btnBack
            // 
            btnBack.Location = new Point(24, 20);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(84, 32);
            btnBack.TabIndex = 10;
            btnBack.Text = "← Back";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;
            // 
            // StudentForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnBack);
            Controls.Add(btnClear);
            Controls.Add(btnDeete);
            Controls.Add(btnUpdate);
            Controls.Add(btnAdd);
            Controls.Add(txtBeltLevel);
            Controls.Add(cmbDiscipline);
            Controls.Add(dtpBirthDate);
            Controls.Add(txtPhone);
            Controls.Add(txtName);
            Controls.Add(lstStudents);
            Name = "StudentForm";
            Text = "StudentForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListBox lstStudents;
        private TextBox txtName;
        private TextBox txtPhone;
        private DateTimePicker dtpBirthDate;
        private ComboBox cmbDiscipline;
        private TextBox txtBeltLevel;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDeete;
        private Button btnClear;
        private Button btnBack;
    }
}