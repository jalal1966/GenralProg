using System;
using System.Linq;
using System.Windows.Forms;
using GenralProg.Models;
using GenralProg.Data;
using Microsoft.Extensions.DependencyInjection;
using System.Drawing;

namespace GenralProg.Forms.Admin
{
    public partial class CreateUserForm : Form
    {
        private readonly IServiceProvider _serviceProvider;

        public CreateUserForm(IServiceProvider serviceProvider)
        {
            InitializeComponent();
            _serviceProvider = serviceProvider;
        }

        private void CreateUserForm_Load(object sender, EventArgs e)
        {
            // Populate role combo box
            cmbRole.Items.Clear();
            cmbRole.Items.Add("Admin");
            cmbRole.Items.Add("User");
            cmbRole.Items.Add("Moderator");
            cmbRole.Items.Add("Guest");
            cmbRole.SelectedIndex = 1; // Default to "User"
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            // Validate inputs
            if (string.IsNullOrWhiteSpace(txtUsername.Text))
            {
                MessageBox.Show("Please enter a username.",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUsername.Focus();
                return;
            }

            if (txtUsername.Text.Length < 3)
            {
                MessageBox.Show("Username must be at least 3 characters long.",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUsername.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Please enter a password.",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassword.Focus();
                return;
            }

            if (txtPassword.Text.Length < 6)
            {
                MessageBox.Show("Password must be at least 6 characters long.",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassword.Focus();
                return;
            }

            if (txtPassword.Text != txtConfirmPassword.Text)
            {
                MessageBox.Show("Password and confirm password do not match.",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtConfirmPassword.Focus();
                return;
            }

            if (cmbRole.SelectedItem == null)
            {
                MessageBox.Show("Please select a role.",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbRole.Focus();
                return;
            }

            try
            {
                using (var scope = _serviceProvider.CreateScope())
                {
                    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

                    // Check if username already exists
                    if (context.Users.Any(u => u.Username == txtUsername.Text))
                    {
                        MessageBox.Show("Username already exists. Please choose a different username.",
                            "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        txtUsername.Focus();
                        return;
                    }

                    // Create new user
                    var newUser = new User
                    {
                        Username = txtUsername.Text.Trim(),
                        PasswordHash = BCrypt.Net.BCrypt.HashPassword(txtPassword.Text),
                        Role = cmbRole.SelectedItem.ToString(),
                        IsActive = chkIsActive.Checked,
                        CreatedAt = DateTime.UtcNow,
                        LastPasswordChangeAt = DateTime.UtcNow,
                        // Force user to change password on first login
                        MustChangePassword = true
                    };

                    context.Users.Add(newUser);
                    context.SaveChanges();

                    MessageBox.Show("User created successfully!\nUser will be required to change password on first login.",
                        "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error creating user: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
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

        private void btnCreate_MouseEnter(object sender, EventArgs e)
        {
            btnCreate.BackColor = Color.FromArgb(39, 174, 96);
        }

        private void btnCreate_MouseLeave(object sender, EventArgs e)
        {
            btnCreate.BackColor = Color.FromArgb(46, 204, 113);
        }

        private void btnCancel_MouseEnter(object sender, EventArgs e)
        {
            btnCancel.BackColor = Color.FromArgb(192, 57, 43);
        }

        private void btnCancel_MouseLeave(object sender, EventArgs e)
        {
            btnCancel.BackColor = Color.FromArgb(231, 76, 60);
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.PasswordChar = chkShowPassword.Checked ? '\0' : '●';
        }

        private void chkShowConfirmPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtConfirmPassword.PasswordChar = chkShowConfirmPassword.Checked ? '\0' : '●';
        }
    }
}
