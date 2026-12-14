using Microsoft.Data.SqlClient;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace Week3_Prototype
{
    public partial class LoginForm : Form
    {
        private const string ConnString =
            @"Server=(localdb)\MSSQLLocalDB;Database=Week4_StudentsDB;Trusted_Connection=True;TrustServerCertificate=True;";

        private readonly UserRepository _userRepo;

        public string SignedInUser { get; private set; } = string.Empty;

        public LoginForm()
        {
            InitializeComponent();
            _userRepo = new UserRepository(ConnString);
        }

        private void btnLogin_Click(object? sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrEmpty(password))
            {
                lblStatus.ForeColor = Color.Firebrick;
                lblStatus.Text = "Invalid username or password";
                return;
            }

            try
            {
                if (_userRepo.ValidateLogin(username, password))
                {
                    SignedInUser = username;
                    AppLogger.Log("INFO", $"User '{username}' signed in.");
                    DialogResult = DialogResult.OK;
                    Close();
                }
                else
                {
                    AppLogger.Log("WARN", $"Failed login attempt for user '{username}'.");
                    lblStatus.ForeColor = Color.Firebrick;
                    lblStatus.Text = "Invalid username or password";
                    txtPassword.Clear();
                    txtPassword.Focus();
                }
            }
            catch (SqlException ex)
            {
                AppLogger.Log("ERROR", $"Login DB error for '{username}': {ex.Message}");
                MessageBox.Show("Database connection error. Please try again later.",
                    "Connection Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRegister_Click(object? sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (username.Length < 3 || username.Length > 50 || password.Length < 6)
            {
                lblStatus.ForeColor = Color.Firebrick;
                lblStatus.Text = "Username must be 3–50 chars and password at least 6 chars.";
                return;
            }

            try
            {
                if (_userRepo.UsernameExists(username))
                {
                    lblStatus.ForeColor = Color.Firebrick;
                    lblStatus.Text = "That username is already taken.";
                    return;
                }

                if (_userRepo.RegisterUser(username, password))
                {
                    AppLogger.Log("INFO", $"Created new user account '{username}'.");
                    lblStatus.ForeColor = Color.DarkGreen;
                    lblStatus.Text = "Account created! Click Login to continue.";
                    txtPassword.Clear();
                    txtPassword.Focus();
                }
            }
            catch (SqlException ex)
            {
                AppLogger.Log("ERROR", $"Register DB error for '{username}': {ex.Message}");
                MessageBox.Show("Database connection error. Please try again later.",
                    "Connection Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
