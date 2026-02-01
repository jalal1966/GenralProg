using System;
using System.Linq;
using System.Windows.Forms;
using GenralProg.Models;
using GenralProg.Data;
using Microsoft.Extensions.DependencyInjection;
using System.Drawing;

namespace GenralProg.Forms.Admin
{
    public partial class AdminForm : Form
    {
        private User currentUser;
        private readonly IServiceProvider _serviceProvider;

        public AdminForm(User user, IServiceProvider serviceProvider)
        {
            InitializeComponent();
            currentUser = user;
            _serviceProvider = serviceProvider;
            InitializeButtonHoverEffects();
        }

        private void AdminForm_Load(object sender, EventArgs e)
        {
            // Set welcome message with username
            lblAdminPanel.Text = $"Welcome {currentUser.Username} Page";

            // Load usernames from database
            LoadUserNames();
        }

        private void LoadUserNames()
        {
            try
            {
                using (var scope = _serviceProvider.CreateScope())
                {
                    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                    var usernames = context.Users
                        .Where(u => u.IsActive)
                        .Select(u => u.Username)
                        .ToList();

                    txtUserName.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                    txtUserName.AutoCompleteSource = AutoCompleteSource.CustomSource;

                    var autoCompleteCollection = new AutoCompleteStringCollection();
                    autoCompleteCollection.AddRange(usernames.ToArray());
                    txtUserName.AutoCompleteCustomSource = autoCompleteCollection;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading usernames: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnChangePassword_Click(object sender, EventArgs e)
        {
            var changePasswordForm = new ChangePasswordForm(currentUser, _serviceProvider);
            if (changePasswordForm.ShowDialog() == DialogResult.OK)
            {
                MessageBox.Show("Password changed successfully!",
                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnResetPassword_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUserName.Text))
            {
                MessageBox.Show("Please enter a username.",
                    "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var result = MessageBox.Show(
                $"Are you sure you want to reset the password for user '{txtUserName.Text}' to '123456789'?",
                "Confirm Reset Password",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    using (var scope = _serviceProvider.CreateScope())
                    {
                        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                        var user = context.Users.FirstOrDefault(u => u.Username == txtUserName.Text);
                        if (user != null)
                        {
                            // Hash the password "123456789"
                            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword("123456789");
                            user.LastPasswordChangeAt = DateTime.UtcNow;
                            // Force user to change password on next login
                            user.MustChangePassword = true;
                            context.SaveChanges();

                            MessageBox.Show("Password reset successfully to '123456789'!\nUser will be required to change password on next login.",
                                "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            txtUserName.Clear();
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
                    MessageBox.Show($"Error resetting password: {ex.Message}",
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnDeleteUser_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUserName.Text))
            {
                MessageBox.Show("Please enter a username.",
                    "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var result = MessageBox.Show(
                $"Are you sure you want to delete user '{txtUserName.Text}'?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                try
                {
                    using (var scope = _serviceProvider.CreateScope())
                    {
                        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                        var user = context.Users.FirstOrDefault(u => u.Username == txtUserName.Text);
                        if (user != null)
                        {
                            if (user.Id == currentUser.Id)
                            {
                                MessageBox.Show("You cannot delete your own account!",
                                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                return;
                            }

                            context.Users.Remove(user);
                            context.SaveChanges();

                            MessageBox.Show("User deleted successfully!",
                                "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            txtUserName.Clear();
                            LoadUserNames(); // Refresh the autocomplete list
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
                    MessageBox.Show($"Error deleting user: {ex.Message}",
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnCreateUser_Click(object sender, EventArgs e)
        {
            var createUserForm = new CreateUserForm(_serviceProvider);
            if (createUserForm.ShowDialog() == DialogResult.OK)
            {
                MessageBox.Show("User created successfully!",
                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadUserNames(); // Refresh the autocomplete list
            }
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show(
                "Are you sure you want to logout?",
                "Confirm Logout",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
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

        private void InitializeButtonHoverEffects()
        {
            // Attach mouse events to all buttons
            foreach (Control control in Controls)
            {
                AttachHoverEventsToPanel(control);
            }

            // Also check inside panels
            AttachHoverEventsToPanel(panelLeft);
            AttachHoverEventsToPanel(panelRight);
        }

        // Individual mouse event handlers for each button
        private void btnLogout_MouseEnter(object sender, EventArgs e)
        {
            btnLogout.BackColor = Color.FromArgb(192, 57, 43);
        }

        private void btnLogout_MouseLeave(object sender, EventArgs e)
        {
            btnLogout.BackColor = Color.FromArgb(231, 76, 60);
        }

        private void btnDeleteUser_MouseEnter(object sender, EventArgs e)
        {
            btnDeleteUser.BackColor = Color.FromArgb(192, 57, 43);
        }

        private void btnDeleteUser_MouseLeave(object sender, EventArgs e)
        {
            btnDeleteUser.BackColor = Color.FromArgb(231, 76, 60);
        }

        private void btnCreateUser_MouseEnter(object sender, EventArgs e)
        {
            btnCreateUser.BackColor = Color.FromArgb(41, 128, 185);
        }

        private void btnCreateUser_MouseLeave(object sender, EventArgs e)
        {
            btnCreateUser.BackColor = Color.FromArgb(52, 152, 219);
        }

        private void btnChangePassword_MouseEnter(object sender, EventArgs e)
        {
            btnChangePassword.BackColor = Color.FromArgb(142, 68, 173);
        }

        private void btnChangePassword_MouseLeave(object sender, EventArgs e)
        {
            btnChangePassword.BackColor = Color.FromArgb(155, 89, 182);
        }

        private void btnResetPassword_MouseEnter(object sender, EventArgs e)
        {
            btnResetPassword.BackColor = Color.FromArgb(230, 126, 34);
        }

        private void btnResetPassword_MouseLeave(object sender, EventArgs e)
        {
            btnResetPassword.BackColor = Color.FromArgb(243, 156, 18);
        }

        private void AttachHoverEventsToPanel(Control panel)
        {
            foreach (Control control in panel.Controls)
            {
                if (control is Button button)
                {
                    // Remove generic handlers if they were previously attached
                    button.MouseEnter -= GenericButton_MouseEnter;
                    button.MouseLeave -= GenericButton_MouseLeave;

                    // Add generic handlers
                    button.MouseEnter += GenericButton_MouseEnter;
                    button.MouseLeave += GenericButton_MouseLeave;
                }

                // Recursively check nested controls
                if (control.HasChildren)
                {
                    foreach (Control child in control.Controls)
                    {
                        if (child is Button childButton)
                        {
                            // Remove generic handlers if they were previously attached
                            childButton.MouseEnter -= GenericButton_MouseEnter;
                            childButton.MouseLeave -= GenericButton_MouseLeave;

                            // Add generic handlers
                            childButton.MouseEnter += GenericButton_MouseEnter;
                            childButton.MouseLeave += GenericButton_MouseLeave;
                        }
                    }
                }
            }
        }

        // Generic button mouse event handlers
        private void GenericButton_MouseEnter(object sender, EventArgs e)
        {
            if (sender is Button button)
            {
                // Darken the button color on hover
                button.BackColor = DarkenColor(button.BackColor, 30);
            }
        }

        private void GenericButton_MouseLeave(object sender, EventArgs e)
        {
            if (sender is Button button)
            {
                // Restore original colors based on button type
                if (button == btnLogout || button == btnDeleteUser)
                    button.BackColor = Color.FromArgb(231, 76, 60);
                else if (button == btnCreateUser)
                    button.BackColor = Color.FromArgb(52, 152, 219);
                else if (button == btnChangePassword)
                    button.BackColor = Color.FromArgb(155, 89, 182);
                else if (button == btnResetPassword)
                    button.BackColor = Color.FromArgb(243, 156, 18);
            }
        }

        private Color DarkenColor(Color color, int amount)
        {
            return Color.FromArgb(
                Math.Max(color.R - amount, 0),
                Math.Max(color.G - amount, 0),
                Math.Max(color.B - amount, 0)
            );
        }

        private void txtUserName_Enter(object sender, EventArgs e)
        {
            txtUserName.BackColor = Color.FromArgb(240, 240, 240);
        }

        private void txtUserName_Leave(object sender, EventArgs e)
        {
            txtUserName.BackColor = Color.White;
        }
    }
}
