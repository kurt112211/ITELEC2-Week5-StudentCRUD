namespace Week3_Prototype
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblPrompt = new Label();
            txtName = new TextBox();
            btnAdd = new Button();
            btnDelete = new Button();
            lblStatus = new Label();
            lblCourse = new Label();
            lblYear = new Label();
            label3 = new Label();
            txtCourse = new TextBox();
            txtYear = new TextBox();
            btnClear = new Button();
            btnUpdate = new Button();
            dgvStudents = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvStudents).BeginInit();
            SuspendLayout();
            // 
            // lblPrompt
            // 
            lblPrompt.AutoSize = true;
            lblPrompt.Location = new Point(33, 55);
            lblPrompt.Name = "lblPrompt";
            lblPrompt.Size = new Size(140, 25);
            lblPrompt.TabIndex = 0;
            lblPrompt.Text = "Enter Full Name:";
            lblPrompt.Click += label1_Click;
            // 
            // txtName
            // 
            txtName.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtName.Location = new Point(33, 83);
            txtName.Name = "txtName";
            txtName.Size = new Size(255, 31);
            txtName.TabIndex = 1;
            txtName.TextChanged += textBox1_TextChanged;
            // 
            // btnAdd
            // 
            btnAdd.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnAdd.Location = new Point(33, 182);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(143, 34);
            btnAdd.TabIndex = 2;
            btnAdd.Text = "&Add";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnDelete
            // 
            btnDelete.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnDelete.Location = new Point(355, 182);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(118, 34);
            btnDelete.TabIndex = 4;
            btnDelete.Text = "&Delete";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // lblStatus
            // 
            lblStatus.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(33, 465);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(64, 25);
            lblStatus.TabIndex = 5;
            lblStatus.Text = "Ready.";
            // 
            // lblCourse
            // 
            lblCourse.AutoSize = true;
            lblCourse.Location = new Point(311, 56);
            lblCourse.Name = "lblCourse";
            lblCourse.Size = new Size(71, 25);
            lblCourse.TabIndex = 6;
            lblCourse.Text = "Course:";
            // 
            // lblYear
            // 
            lblYear.AutoSize = true;
            lblYear.Location = new Point(488, 56);
            lblYear.Name = "lblYear";
            lblYear.Size = new Size(134, 25);
            lblYear.TabIndex = 7;
            lblYear.Text = "Year Level (1-4):";
            lblYear.Click += label2_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(929, 84);
            label3.Name = "label3";
            label3.Size = new Size(0, 25);
            label3.TabIndex = 8;
            // 
            // txtCourse
            // 
            txtCourse.Location = new Point(311, 84);
            txtCourse.Name = "txtCourse";
            txtCourse.Size = new Size(150, 31);
            txtCourse.TabIndex = 9;
            // 
            // txtYear
            // 
            txtYear.Location = new Point(488, 84);
            txtYear.Name = "txtYear";
            txtYear.Size = new Size(134, 31);
            txtYear.TabIndex = 10;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(513, 182);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(112, 34);
            btnClear.TabIndex = 11;
            btnClear.Text = "&Clear";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(206, 182);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(112, 34);
            btnUpdate.TabIndex = 12;
            btnUpdate.Text = "&Update";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // dgvStudents
            // 
            dgvStudents.AllowUserToAddRows = false;
            dgvStudents.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvStudents.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvStudents.Location = new Point(33, 239);
            dgvStudents.MultiSelect = false;
            dgvStudents.Name = "dgvStudents";
            dgvStudents.ReadOnly = true;
            dgvStudents.RowHeadersWidth = 62;
            dgvStudents.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvStudents.Size = new Size(592, 223);
            dgvStudents.TabIndex = 13;
            dgvStudents.CellContentClick += dgvStudents_CellContentClick;
            dgvStudents.SelectionChanged += dgvStudents_SelectionChanged;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1274, 581);
            Controls.Add(dgvStudents);
            Controls.Add(btnUpdate);
            Controls.Add(btnClear);
            Controls.Add(txtYear);
            Controls.Add(txtCourse);
            Controls.Add(label3);
            Controls.Add(lblYear);
            Controls.Add(lblCourse);
            Controls.Add(lblStatus);
            Controls.Add(btnDelete);
            Controls.Add(btnAdd);
            Controls.Add(txtName);
            Controls.Add(lblPrompt);
            Name = "Form1";
            Text = "Week 3 Prototype - Queue Manager";
            ((System.ComponentModel.ISupportInitialize)dgvStudents).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblPrompt;
        private TextBox txtName;
        private Button btnAdd;
        private Button btnDelete;
        private Label lblStatus;
        private Label lblCourse;
        private Label lblYear;
        private Label label3;
        private TextBox txtCourse;
        private TextBox txtYear;
        private Button btnClear;
        private Button btnUpdate;
        private DataGridView dgvStudents;
    }
}
