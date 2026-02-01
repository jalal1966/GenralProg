using System;
using System.Linq;
using System.Windows.Forms;
using GenralProg.Models;
using GenralProg.Data;
using Microsoft.Extensions.DependencyInjection;

namespace GenralProg.Forms.Admin
{
    public partial class ChangePasswordForm : Form
    {
        private User currentUser;
        private readonly IServiceProvider _serviceProvider;

        public ChangePasswordForm(User user, IServiceProvider serviceProvider)
        {
            InitializeComponent();
            currentUser = user;
            _serviceProvider = serviceProvider;
        }

        private void ChangePasswordForm_Load(object sender, EventArgs e)
        {
           // lblUsername.Text = $"Username: {currentUser.Username}";
            lblCurrentUser.Text = $"{currentUser.Username}";
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            // Validate inputs
            if (string.IsNullOrWhiteSpace(txtOldPassword.Text))
            {
                MessageBox.Show("Please enter your old password.", 
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtOldPassword.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtNewPassword.Text))
            {
                MessageBox.Show("Please enter a new password.", 
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNewPassword.Focus();
                return;
            }

            if (txtNewPassword.Text.Length < 6)
            {
                MessageBox.Show("Password must be at least 6 characters long.", 
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNewPassword.Focus();
                return;
            }

            if (txtNewPassword.Text != txtConfirmPassword.Text)
            {
                MessageBox.Show("New password and confirm password do not match.", 
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtConfirmPassword.Focus();
                return;
            }

            try
            {
                using (var scope = _serviceProvider.CreateScope())
                {
                    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                    var user = context.Users.FirstOrDefault(u => u.Id == currentUser.Id);
                    if (user != null)
                    {
                        // Verify old password
                        if (!BCrypt.Net.BCrypt.Verify(txtOldPassword.Text, user.PasswordHash))
                        {
                            MessageBox.Show("Old password is incorrect.", 
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            txtOldPassword.Focus();
                            return;
                        }

                        // Update password
                        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(txtNewPassword.Text);
                        user.LastPasswordChangeAt = DateTime.UtcNow;
                        context.SaveChanges();

                        this.DialogResult = DialogResult.OK;
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("User not found.", 
                            "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error changing password: {ex.Message}", 
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
        // Add these methods to ChangePasswordForm.cs
        private void txtField_Enter(object sender, EventArgs e)
        {
            if (sender is TextBox textBox)
            {
                textBox.BackColor = Color.FromArgb(240, 240, 240);
            }
        }

        private void txtField_Leave(object sender, EventArgs e)
        {
            if (sender is TextBox textBox)
            {
                textBox.BackColor = Color.White;
            }
        }

        private void btnSave_MouseEnter(object sender, EventArgs e)
        {
            btnSave.BackColor = Color.FromArgb(39, 174, 96);
        }

        private void btnSave_MouseLeave(object sender, EventArgs e)
        {
            btnSave.BackColor = Color.FromArgb(46, 204, 113);
        }

        private void btnCancel_MouseEnter(object sender, EventArgs e)
        {
            btnCancel.BackColor = Color.FromArgb(192, 57, 43);
        }

        private void btnCancel_MouseLeave(object sender, EventArgs e)
        {
            btnCancel.BackColor = Color.FromArgb(231, 76, 60);
        }

        private void chkShowOldPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtOldPassword.PasswordChar = chkShowOldPassword.Checked ? '\0' : '●';
        }

        private void chkShowNewPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtNewPassword.PasswordChar = chkShowNewPassword.Checked ? '\0' : '●';
        }

        private void chkShowConfirmPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtConfirmPassword.PasswordChar = chkShowConfirmPassword.Checked ? '\0' : '●';
        }
    }
}
