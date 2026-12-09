using System;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace Week3_Prototype
{
    public partial class Form1 : Form
    {
        private const string ConnString =
            @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=Week4_StudentsDB;Integrated Security=True;TrustServerCertificate=True;";

        private readonly StudentRepository _repo;
        private int _selectedStudentId = -1;
        private bool _isClearing = false;

        public Form1()
        {
            InitializeComponent();
            _repo = new StudentRepository(ConnString);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            dgvStudents.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvStudents.MultiSelect = false;
            LoadStudents();
            ClearForm();
        }

        private void LoadStudents()
        {
            try
            {
                _isClearing = true;
                dgvStudents.DataSource = _repo.GetAll();
                dgvStudents.ClearSelection();
                dgvStudents.CurrentCell = null;
                SetStatus("Records loaded.", Color.DarkGreen);
            }
            catch (SqlException)
            {
                ShowFriendlyDbError();
            }
            finally
            {
                _isClearing = false;
            }
        }

        private bool TryValidateInputs(out Student student)
        {
            student = new Student();
            string name = txtName.Text.Trim();
            string course = txtCourse.Text.Trim();
            string yearText = txtYear.Text.Trim();

            if (string.IsNullOrWhiteSpace(name) || name.Length > 100)
            {
                ShowValidationError("Full Name is required (1–100 characters).", txtName);
                return false;
            }

            if (string.IsNullOrWhiteSpace(course) || course.Length > 20)
            {
                ShowValidationError("Course is required (1–20 characters).", txtCourse);
                return false;
            }

            if (!int.TryParse(yearText, out int year) || year < 1 || year > 4)
            {
                ShowValidationError("Year Level must be a whole number between 1 and 4.", txtYear);
                return false;
            }

            student.StudentId = _selectedStudentId;
            student.FullName = name;
            student.Course = course;
            student.YearLevel = year;
            return true;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!TryValidateInputs(out Student student)) return;

            try
            {
                if (_repo.Add(student))
                {
                    ClearForm();
                    LoadStudents();
                    SetStatus($"Added \"{student.FullName}\".", Color.DarkGreen);
                }
            }
            catch (SqlException)
            {
                ShowFriendlyDbError();
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (_selectedStudentId <= 0)
            {
                ShowValidationError("Select a student row from the table first.", dgvStudents);
                return;
            }

            if (!TryValidateInputs(out Student student)) return;

            try
            {
                if (_repo.Update(student))
                {
                    ClearForm();
                    LoadStudents();
                    SetStatus($"Updated Student ID #{student.StudentId}.", Color.DarkGreen);
                }
                else
                {
                    SetStatus("No record was updated. It may have been removed.", Color.Firebrick);
                }
            }
            catch (SqlException)
            {
                ShowFriendlyDbError();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (_selectedStudentId <= 0)
            {
                ShowValidationError("Select a student row to delete.", dgvStudents);
                return;
            }

            DialogResult confirm = MessageBox.Show(
                $"Delete Student ID #{_selectedStudentId} ({txtName.Text.Trim()})?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes)
            {
                SetStatus("Deletion canceled.", SystemColors.ControlText);
                return;
            }

            try
            {
                if (_repo.Delete(_selectedStudentId))
                {
                    ClearForm();
                    LoadStudents();
                    SetStatus("Student record deleted.", Color.DarkGreen);
                }
            }
            catch (SqlException)
            {
                ShowFriendlyDbError();
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
            SetStatus("Form cleared.", SystemColors.ControlText);
        }

        private void dgvStudents_SelectionChanged(object sender, EventArgs e)
        {
            if (_isClearing) return;

            if (dgvStudents.SelectedRows.Count > 0 && dgvStudents.CurrentRow?.DataBoundItem is Student selected)
            {
                _selectedStudentId = selected.StudentId;
                txtName.Text = selected.FullName;
                txtCourse.Text = selected.Course;
                txtYear.Text = selected.YearLevel.ToString();
            }
        }

        private void ClearForm()
        {
            _isClearing = true;
            try
            {
                _selectedStudentId = -1;
                dgvStudents.ClearSelection();
                dgvStudents.CurrentCell = null;
                txtName.Clear();
                txtCourse.Clear();
                txtYear.Clear();
                txtName.Focus();
            }
            finally
            {
                _isClearing = false;
            }
        }

        private void ShowValidationError(string message, Control target)
        {
            SetStatus($"Validation Error: {message}", Color.Firebrick);
            MessageBox.Show(message, "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            target.Focus();
        }

        private void ShowFriendlyDbError()
        {
            SetStatus("Database connection error. Please try again later.", Color.Firebrick);
            MessageBox.Show(
                "Unable to complete the database operation. Please verify the database service is running and try again.",
                "Database Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }

        private void SetStatus(string text, Color color)
        {
            lblStatus.Text = text;
            lblStatus.ForeColor = color;
        }

        // Kept intact so Form1.Designer.cs builds cleanly without missing-reference errors
        private void textBox1_TextChanged(object sender, EventArgs e) { }
        private void label1_Click(object sender, EventArgs e) { }
        private void label2_Click(object sender, EventArgs e) { }
        private void dgvStudents_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
    }
}