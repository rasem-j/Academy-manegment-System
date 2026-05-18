namespace Academy_Manager_1.UI
{
    partial class ClassForm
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
            ClassesList = new ListBox();
            txtName = new TextBox();
            cmbDiscipline = new ComboBox();
            txtSchedule = new TextBox();
            nudCapacity = new NumericUpDown();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            textBox1 = new TextBox();
            btnBack = new Button();
            ((System.ComponentModel.ISupportInitialize)nudCapacity).BeginInit();
            SuspendLayout();
            // 
            // ClassesList
            // 
            ClassesList.FormattingEnabled = true;
            ClassesList.Location = new Point(30, 106);
            ClassesList.Name = "ClassesList";
            ClassesList.ScrollAlwaysVisible = true;
            ClassesList.Size = new Size(758, 164);
            ClassesList.TabIndex = 0;
            ClassesList.Tag = "";
            ClassesList.SelectedIndexChanged += ClassesList_SelectedIndexChanged;
            // 
            // txtName
            // 
            txtName.Location = new Point(44, 51);
            txtName.Name = "txtName";
            txtName.Size = new Size(88, 27);
            txtName.TabIndex = 1;
            txtName.Text = "class Name";
            // 
            // cmbDiscipline
            // 
            cmbDiscipline.FormattingEnabled = true;
            cmbDiscipline.Location = new Point(138, 51);
            cmbDiscipline.Name = "cmbDiscipline";
            cmbDiscipline.Size = new Size(209, 28);
            cmbDiscipline.TabIndex = 2;
            cmbDiscipline.Text = "Taekwondo or Kickboxing";
            // 
            // txtSchedule
            // 
            txtSchedule.Location = new Point(492, 52);
            txtSchedule.Name = "txtSchedule";
            txtSchedule.Size = new Size(276, 27);
            txtSchedule.TabIndex = 3;
            txtSchedule.Text = "e.g. Monday 18:00";
            // 
            // nudCapacity
            // 
            nudCapacity.Location = new Point(364, 52);
            nudCapacity.Name = "nudCapacity";
            nudCapacity.Size = new Size(105, 27);
            nudCapacity.TabIndex = 4;
            nudCapacity.ValueChanged += nudCapacity_ValueChanged;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(53, 298);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(148, 91);
            btnAdd.TabIndex = 5;
            btnAdd.Text = "add class";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click_1;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(299, 298);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(148, 90);
            btnUpdate.TabIndex = 6;
            btnUpdate.Text = "update class";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.OrangeRed;
            btnDelete.Location = new Point(551, 299);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(148, 90);
            btnDelete.TabIndex = 7;
            btnDelete.Text = "delete class";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(580, 16);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(93, 27);
            textBox1.TabIndex = 8;
            textBox1.Text = "Schedule";
            textBox1.TextAlign = HorizontalAlignment.Center;
            textBox1.TextChanged += textBox1_TextChanged;
            // 
            // btnBack
            // 
            btnBack.Location = new Point(30, 16);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(94, 29);
            btnBack.TabIndex = 9;
            btnBack.Text = "← Back";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += button1_Click;
            // 
            // ClassForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnBack);
            Controls.Add(textBox1);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnAdd);
            Controls.Add(nudCapacity);
            Controls.Add(txtSchedule);
            Controls.Add(cmbDiscipline);
            Controls.Add(txtName);
            Controls.Add(ClassesList);
            Name = "ClassForm";
            Text = "ClassForm";
            ((System.ComponentModel.ISupportInitialize)nudCapacity).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListBox ClassesList;
        private TextBox txtName;
        private ComboBox cmbDiscipline;
        private TextBox txtSchedule;
        private NumericUpDown nudCapacity;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private TextBox textBox1;
        private Button btnBack;
    }
}