using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace Week3_Prototype
{
    public partial class Form1 : Form
    {
        private const string ConnString =
            @"Server=(localdb)\MSSQLLocalDB;Database=Week4_StudentsDB;Trusted_Connection=True;TrustServerCertificate=True;";

        private readonly StudentRepository _repo;
        private readonly string _signedInUser;
        private int _selectedStudentId = -1;
        private bool _isClearing = false;

        public Form1() : this("Guest")
        {
        }

        public Form1(string signedInUser)
        {
            InitializeComponent();
            _signedInUser = signedInUser;
            _repo = new StudentRepository(ConnString);
            Text = $"Student Record Manager v{Application.ProductVersion} — User: {_signedInUser}";
        }

        private void Form1_Load(object? sender, EventArgs e)
        {
            LoadStudents();
            string savedCourse = AppLogger.LoadLastCourse();
            if (!string.IsNullOrWhiteSpace(savedCourse))
            {
                txtCourse.Text = savedCourse;
            }
        }

        private void LoadStudents()
        {
            try
            {
                List<Student> students = _repo.GetAll();
                _isClearing = true;
                dgvStudents.DataSource = null;
                dgvStudents.DataSource = students;
                dgvStudents.ClearSelection();
                _selectedStudentId = -1;
                _isClearing = false;
                SetStatus("Records loaded.", Color.DarkGreen);
            }
            catch (SqlException ex)
            {
                _isClearing = false;
                AppLogger.Log("ERROR", $"LoadStudents DB failure (user '{_signedInUser}'): {ex.Message}");
                ShowFriendlyDbError();
            }
        }

        private bool TryValidateInputs(out Student student)
        {
            student = new Student();
            string fullName = txtName.Text.Trim();
            string course = txtCourse.Text.Trim();
            string yearText = txtYear.Text.Trim();

            if (string.IsNullOrWhiteSpace(fullName) || fullName.Length > 100)
            {
                ShowValidationError("Full Name is required (1–100 characters).", txtName);
                return false;
            }

            if (string.IsNullOrWhiteSpace(course) || course.Length > 20)
            {
                ShowValidationError("Course is required (1–20 characters).", txtCourse);
                return false;
            }

            if (!int.TryParse(yearText, out int yearLevel) || yearLevel < 1 || yearLevel > 4)
            {
                ShowValidationError("Year Level must be a whole number between 1 and 4.", txtYear);
                return false;
            }

            student.FullName = fullName;
            student.Course = course;
            student.YearLevel = yearLevel;
            return true;
        }

        private void btnAdd_Click(object? sender, EventArgs e)
        {
            if (!TryValidateInputs(out Student student))
                return;

            try
            {
                if (_repo.Add(student))
                {
                    AppLogger.SaveLastCourse(student.Course, out string? fileWarning);
                    LoadStudents();
                    ClearForm(restoreLastCourse: true);

                    if (fileWarning != null)
                        SetStatus($"Added \"{student.FullName}\" (Warning: {fileWarning})", Color.DarkOrange);
                    else
                        SetStatus($"Added \"{student.FullName}\".", Color.DarkGreen);
                }
            }
            catch (SqlException ex)
            {
                AppLogger.Log("ERROR", $"Add student DB failure (user '{_signedInUser}'): {ex.Message}");
                ShowFriendlyDbError();
            }
        }

        private void btnUpdate_Click(object? sender, EventArgs e)
        {
            if (_selectedStudentId <= 0)
            {
                MessageBox.Show("Please select a student record from the table first.",
                    "No Record Selected", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (!TryValidateInputs(out Student student))
                return;

            student.StudentId = _selectedStudentId;

            try
            {
                if (_repo.Update(student))
                {
                    AppLogger.SaveLastCourse(student.Course, out _);
                    int updatedId = student.StudentId;
                    LoadStudents();
                    ClearForm(restoreLastCourse: true);
                    SetStatus($"Updated Student ID #{updatedId}.", Color.DarkGreen);
                }
            }
            catch (SqlException ex)
            {
                AppLogger.Log("ERROR", $"Update student #{_selectedStudentId} DB failure (user '{_signedInUser}'): {ex.Message}");
                ShowFriendlyDbError();
            }
        }

        private void btnDelete_Click(object? sender, EventArgs e)
        {
            if (_selectedStudentId <= 0)
            {
                MessageBox.Show("Please select a student record to delete.",
                    "No Record Selected", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var confirm = MessageBox.Show(
                $"Are you sure you want to delete Student ID #{_selectedStudentId}?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes)
            {
                SetStatus("Deletion canceled.", Color.DimGray);
                return;
            }

            try
            {
                if (_repo.Delete(_selectedStudentId))
                {
                    LoadStudents();
                    ClearForm(restoreLastCourse: true);
                    SetStatus("Student record deleted.", Color.DarkGreen);
                }
            }
            catch (SqlException ex)
            {
                AppLogger.Log("ERROR", $"Delete student #{_selectedStudentId} DB failure (user '{_signedInUser}'): {ex.Message}");
                ShowFriendlyDbError();
            }
        }

        private void btnClear_Click(object? sender, EventArgs e)
        {
            ClearForm(restoreLastCourse: false);
            SetStatus("Form cleared.", Color.DimGray);
        }

        private void btnExportCsv_Click(object? sender, EventArgs e)
        {
            try
            {
                List<Student> students = _repo.GetAll();
                using var sfd = new SaveFileDialog
                {
                    Filter = "CSV files (*.csv)|*.csv",
                    FileName = $"Students_Report_{DateTime.Now:yyyyMMdd}.csv",
                    Title = "Export Student Report to CSV"
                };

                if (sfd.ShowDialog() != DialogResult.OK)
                    return;

                var sb = new StringBuilder();
                sb.AppendLine($"\"Student Roster Report — Exported {DateTime.Now:yyyy-MM-dd HH:mm} by {_signedInUser.Replace("\"", "\"\"")}\"");
                sb.AppendLine("StudentId,FullName,Course,YearLevel");

                foreach (var s in students)
                {
                    sb.AppendLine($"{s.StudentId},{EscapeCsv(s.FullName)},{EscapeCsv(s.Course)},{s.YearLevel}");
                }

                File.WriteAllText(sfd.FileName, sb.ToString(), new UTF8Encoding(true));
                AppLogger.Log("INFO", $"Exported CSV report ({students.Count} rows) by '{_signedInUser}'.");
                SetStatus($"Exported {students.Count} records to CSV.", Color.DarkGreen);
            }
            catch (SqlException ex)
            {
                AppLogger.Log("ERROR", $"CSV Export DB failure (user '{_signedInUser}'): {ex.Message}");
                ShowFriendlyDbError();
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                AppLogger.Log("ERROR", $"CSV Export file failure (user '{_signedInUser}'): {ex.Message}");
                MessageBox.Show("Could not write the CSV file. Check that it is not open in Excel.",
                    "Export Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static string EscapeCsv(string? value)
        {
            string escaped = (value ?? string.Empty).Replace("\"", "\"\"");
            return $"\"{escaped}\"";
        }

        private void dgvStudents_SelectionChanged(object? sender, EventArgs e)
        {
            if (_isClearing || dgvStudents.CurrentRow?.DataBoundItem is not Student selected)
                return;

            _selectedStudentId = selected.StudentId;
            txtName.Text = selected.FullName;
            txtCourse.Text = selected.Course;
            txtYear.Text = selected.YearLevel.ToString();
        }

        private void ClearForm(bool restoreLastCourse)
        {
            _isClearing = true;
            txtName.Clear();
            txtCourse.Text = restoreLastCourse ? AppLogger.LoadLastCourse() : string.Empty;
            txtYear.Clear();
            dgvStudents.ClearSelection();
            _selectedStudentId = -1;
            _isClearing = false;
            txtName.Focus();
        }

        private void ShowValidationError(string message, Control target)
        {
            SetStatus(message, Color.Firebrick);
            MessageBox.Show(message, "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            target.Focus();
        }

        private void ShowFriendlyDbError()
        {
            SetStatus("Database connection error. Please try again later.", Color.Firebrick);
            MessageBox.Show("Database connection error. Please try again later.",
                "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void SetStatus(string message, Color color)
        {
            lblStatus.ForeColor = color;
            lblStatus.Text = message;
        }
    }
}
