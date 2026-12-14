using System.Drawing;
using System.Windows.Forms;

namespace Week3_Prototype
{
    partial class LoginForm
    {
        private System.ComponentModel.IContainer? components = null;
        private Label lblHeader = null!;
        private Label lblUsername = null!;
        private TextBox txtUsername = null!;
        private Label lblPassword = null!;
        private TextBox txtPassword = null!;
        private Button btnLogin = null!;
        private Button btnRegister = null!;
        private Label lblStatus = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblHeader = new Label();
            lblUsername = new Label();
            txtUsername = new TextBox();
            lblPassword = new Label();
            txtPassword = new TextBox();
            btnLogin = new Button();
            btnRegister = new Button();
            lblStatus = new Label();
            SuspendLayout();

            lblHeader.AutoSize = true;
            lblHeader.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblHeader.Location = new Point(24, 18);
            lblHeader.Text = "Student Record Manager — Sign In";

            lblUsername.AutoSize = true;
            lblUsername.Location = new Point(24, 58);
            lblUsername.Text = "Username:";

            txtUsername.Location = new Point(24, 78);
            txtUsername.Size = new Size(290, 23);

            lblPassword.AutoSize = true;
            lblPassword.Location = new Point(24, 112);
            lblPassword.Text = "Password:";

            txtPassword.Location = new Point(24, 132);
            txtPassword.Size = new Size(290, 23);
            txtPassword.UseSystemPasswordChar = true;

            btnLogin.Location = new Point(24, 172);
            btnLogin.Size = new Size(135, 32);
            btnLogin.Text = "Login";
            btnLogin.Click += btnLogin_Click;

            btnRegister.Location = new Point(179, 172);
            btnRegister.Size = new Size(165, 32);
            btnRegister.Text = "Create Account";
            btnRegister.Click += btnRegister_Click;

            lblStatus.ForeColor = Color.Firebrick;
            lblStatus.Location = new Point(24, 212);
            lblStatus.Size = new Size(390, 44);
            lblStatus.Text = "";

            AcceptButton = btnLogin;
            ClientSize = new Size(440, 280);
            Controls.Add(lblHeader);
            Controls.Add(lblUsername);
            Controls.Add(txtUsername);
            Controls.Add(lblPassword);
            Controls.Add(txtPassword);
            Controls.Add(btnLogin);
            Controls.Add(btnRegister);
            Controls.Add(lblStatus);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Sign In";
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
