namespace Week3_Prototype
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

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
            btnExportCsv = new Button();
            dgvStudents = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvStudents).BeginInit();
            SuspendLayout();

            lblPrompt.AutoSize = true;
            lblPrompt.Location = new Point(33, 55);
            lblPrompt.Name = "lblPrompt";
            lblPrompt.Size = new Size(140, 25);
            lblPrompt.TabIndex = 0;
            lblPrompt.Text = "Enter Full Name:";

            txtName.Location = new Point(33, 83);
            txtName.Name = "txtName";
            txtName.Size = new Size(255, 31);
            txtName.TabIndex = 1;

            btnAdd.Location = new Point(33, 182);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(130, 34);
            btnAdd.TabIndex = 2;
            btnAdd.Text = "&Add";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;

            btnUpdate.Location = new Point(178, 182);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(112, 34);
            btnUpdate.TabIndex = 3;
            btnUpdate.Text = "&Update";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;

            btnDelete.Location = new Point(305, 182);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(112, 34);
            btnDelete.TabIndex = 4;
            btnDelete.Text = "&Delete";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;

            btnClear.Location = new Point(432, 182);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(112, 34);
            btnClear.TabIndex = 5;
            btnClear.Text = "&Clear";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;

            btnExportCsv.Location = new Point(559, 182);
            btnExportCsv.Name = "btnExportCsv";
            btnExportCsv.Size = new Size(140, 34);
            btnExportCsv.TabIndex = 6;
            btnExportCsv.Text = "&Export CSV";
            btnExportCsv.UseVisualStyleBackColor = true;
            btnExportCsv.Click += btnExportCsv_Click;

            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(33, 475);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(64, 25);
            lblStatus.TabIndex = 7;
            lblStatus.Text = "Ready.";

            lblCourse.AutoSize = true;
            lblCourse.Location = new Point(311, 56);
            lblCourse.Name = "lblCourse";
            lblCourse.Size = new Size(71, 25);
            lblCourse.TabIndex = 8;
            lblCourse.Text = "Course:";

            lblYear.AutoSize = true;
            lblYear.Location = new Point(488, 56);
            lblYear.Name = "lblYear";
            lblYear.Size = new Size(134, 25);
            lblYear.TabIndex = 9;
            lblYear.Text = "Year Level (1-4):";

            label3.AutoSize = true;
            label3.Location = new Point(929, 84);
            label3.Name = "label3";
            label3.Size = new Size(0, 25);
            label3.TabIndex = 10;

            txtCourse.Location = new Point(311, 84);
            txtCourse.Name = "txtCourse";
            txtCourse.Size = new Size(150, 31);
            txtCourse.TabIndex = 11;

            txtYear.Location = new Point(488, 84);
            txtYear.Name = "txtYear";
            txtYear.Size = new Size(134, 31);
            txtYear.TabIndex = 12;

            dgvStudents.AllowUserToAddRows = false;
            dgvStudents.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvStudents.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvStudents.Location = new Point(33, 239);
            dgvStudents.MultiSelect = false;
            dgvStudents.Name = "dgvStudents";
            dgvStudents.ReadOnly = true;
            dgvStudents.RowHeadersWidth = 62;
            dgvStudents.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvStudents.Size = new Size(666, 223);
            dgvStudents.TabIndex = 13;
            dgvStudents.SelectionChanged += dgvStudents_SelectionChanged;

            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(740, 530);
            Controls.Add(dgvStudents);
            Controls.Add(btnExportCsv);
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
            Text = "Student Record Manager";
            Load += Form1_Load;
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
        private Button btnExportCsv;
        private DataGridView dgvStudents;
    }
}
