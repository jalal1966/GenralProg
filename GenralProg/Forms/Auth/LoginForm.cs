using Microsoft.Extensions.DependencyInjection;
using GenralProg.Forms.Admin;
using GenralProg.Helpers;
using GenralProg.Models;
using GenralProg.Services;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace GenralProg.Forms.Auth
{
    public partial class LoginForm : Form
    {
        private readonly AuthService _authService;
        private readonly IServiceProvider _serviceProvider;

        public LoginForm(AuthService authService, IServiceProvider serviceProvider)
        {
            InitializeComponent();
            _authService = authService;
            _serviceProvider = serviceProvider;
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = true;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            // Use the injected _authService instead of creating a new instance
            User user = _authService.Login(txtUsername.Text, txtPassword.Text);

            if (user == null)
            {
                MessageBox.Show("Invalid username or password");
                return;
            }

            // Check if user must change password
            if (user.MustChangePassword)
            {
                MessageBox.Show("You must change your password before continuing.",
                    "Password Change Required",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                var forceChangePasswordForm = new ForceChangePasswordForm(user, _serviceProvider);
                if (forceChangePasswordForm.ShowDialog() == DialogResult.OK)
                {
                    // Password changed successfully, now open dashboard
                    OpenDashboard(user);
                }
                else
                {
                    // User cancelled password change, return to login
                    MessageBox.Show("Password change is required. Please try logging in again.",
                        "Login Cancelled",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
            }
            else
            {
                // Normal login, open dashboard
                OpenDashboard(user);
            }
        }

        private void OpenDashboard(User user)
        {
            Form dashboard;

            switch (user.Role)
            {
                case "Admin":
                    dashboard = new AdminForm(user, _serviceProvider);
                    break;
                // TODO : Add other roles and their corresponding forms here
                case "User":
                    dashboard = new UserForm(user);
                    break;
                case "Management":
                    dashboard = new ManagementForm(user);
                    break;
                default:
                    MessageBox.Show("Unknown role");
                    return;
            }

            dashboard.Show();
            this.Hide();
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        // Add these methods to LoginForm.cs
        private void txtUsername_Enter(object sender, EventArgs e)
        {
            txtUsername.BackColor = Color.FromArgb(240, 240, 240);
        }

        private void txtUsername_Leave(object sender, EventArgs e)
        {
            txtUsername.BackColor = Color.White;
        }

        private void txtPassword_Enter(object sender, EventArgs e)
        {
            txtPassword.BackColor = Color.FromArgb(240, 240, 240);
        }

        private void txtPassword_Leave(object sender, EventArgs e)
        {
            txtPassword.BackColor = Color.White;
        }

        private void btnLogin_MouseEnter(object sender, EventArgs e)
        {
            btnLogin.BackColor = Color.FromArgb(41, 128, 185);
        }

        private void btnLogin_MouseLeave(object sender, EventArgs e)
        {
            btnLogin.BackColor = Color.FromArgb(52, 152, 219);
        }

        private void btnExit_MouseEnter(object sender, EventArgs e)
        {
            btnExit.BackColor = Color.FromArgb(192, 57, 43);
        }

        private void btnExit_MouseLeave(object sender, EventArgs e)
        {
            btnExit.BackColor = Color.FromArgb(231, 76, 60);
        }
    }
}
