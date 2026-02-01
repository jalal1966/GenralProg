using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using GenralProg.Models;
using GenralProg.Data;
using Microsoft.Extensions.DependencyInjection;

namespace GenralProg.Forms.Admin
{
    public partial class ForceChangePasswordForm : Form
    {
        private User currentUser;
        private readonly IServiceProvider _serviceProvider;

        // UI Controls
        private Label lblTitle;
        private Label lblInfo;
        private Label lblCurrentPassword;
        private Label lblNewPassword;
        private Label lblConfirmPassword;
        private TextBox txtCurrentPassword;
        private TextBox txtNewPassword;
        private TextBox txtConfirmPassword;
        private CheckBox chkShowCurrentPassword;
        private CheckBox chkShowNewPassword;
        private CheckBox chkShowConfirmPassword;
        private Button btnChangePassword;
        private Button btnCancel;
        private Panel panelMain;

        public ForceChangePasswordForm(User user, IServiceProvider serviceProvider)
        {
            currentUser = user;
            _serviceProvider = serviceProvider;
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Change Password Required";
            this.Size = new Size(500, 550);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = Color.FromArgb(236, 240, 241);

            // Main Panel
            panelMain = new Panel
            {
                Location = new Point(30, 20),
                Size = new Size(420, 480),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            // Title Label
            lblTitle = new Label
            {
                Text = "Password Change Required",
                Location = new Point(20, 20),
                Size = new Size(380, 35),
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.FromArgb(231, 76, 60),
                TextAlign = ContentAlignment.MiddleCenter
            };

            // Info Label
            lblInfo = new Label
            {
                Text = "For security reasons, you must change your password before continuing.\n\nPlease enter your current password and choose a new secure password.",
                Location = new Point(20, 65),
                Size = new Size(380, 60),
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.FromArgb(52, 73, 94),
                TextAlign = ContentAlignment.TopLeft
            };

            // Current Password Label
            lblCurrentPassword = new Label
            {
                Text = "Current Password:",
                Location = new Point(20, 140),
                Size = new Size(150, 20),
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(52, 73, 94)
            };

            // Current Password TextBox
            txtCurrentPassword = new TextBox
            {
                Location = new Point(20, 165),
                Size = new Size(380, 30),
                Font = new Font("Segoe UI", 11),
                PasswordChar = '●'
            };
            txtCurrentPassword.Enter += TxtField_Enter;
            txtCurrentPassword.Leave += TxtField_Leave;

            // Show Current Password CheckBox
            chkShowCurrentPassword = new CheckBox
            {
                Text = "Show Password",
                Location = new Point(20, 200),
                Size = new Size(150, 20),
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.FromArgb(52, 73, 94)
            };
            chkShowCurrentPassword.CheckedChanged += ChkShowCurrentPassword_CheckedChanged;

            // New Password Label
            lblNewPassword = new Label
            {
                Text = "New Password:",
                Location = new Point(20, 235),
                Size = new Size(150, 20),
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(52, 73, 94)
            };

            // New Password TextBox
            txtNewPassword = new TextBox
            {
                Location = new Point(20, 260),
                Size = new Size(380, 30),
                Font = new Font("Segoe UI", 11),
                PasswordChar = '●'
            };
            txtNewPassword.Enter += TxtField_Enter;
            txtNewPassword.Leave += TxtField_Leave;

            // Show New Password CheckBox
            chkShowNewPassword = new CheckBox
            {
                Text = "Show Password",
                Location = new Point(20, 295),
                Size = new Size(150, 20),
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.FromArgb(52, 73, 94)
            };
            chkShowNewPassword.CheckedChanged += ChkShowNewPassword_CheckedChanged;

            // Confirm Password Label
            lblConfirmPassword = new Label
            {
                Text = "Confirm New Password:",
                Location = new Point(20, 330),
                Size = new Size(200, 20),
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(52, 73, 94)
            };

            // Confirm Password TextBox
            txtConfirmPassword = new TextBox
            {
                Location = new Point(20, 355),
                Size = new Size(380, 30),
                Font = new Font("Segoe UI", 11),
                PasswordChar = '●'
            };
            txtConfirmPassword.Enter += TxtField_Enter;
            txtConfirmPassword.Leave += TxtField_Leave;

            // Show Confirm Password CheckBox
            chkShowConfirmPassword = new CheckBox
            {
                Text = "Show Password",
                Location = new Point(20, 390),
                Size = new Size(150, 20),
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.FromArgb(52, 73, 94)
            };
            chkShowConfirmPassword.CheckedChanged += ChkShowConfirmPassword_CheckedChanged;

            // Change Password Button
            btnChangePassword = new Button
            {
                Text = "Change Password",
                Location = new Point(20, 430),
                Size = new Size(180, 40),
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                BackColor = Color.FromArgb(46, 204, 113),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnChangePassword.FlatAppearance.BorderSize = 0;
            btnChangePassword.Click += BtnChangePassword_Click;
            btnChangePassword.MouseEnter += BtnChangePassword_MouseEnter;
            btnChangePassword.MouseLeave += BtnChangePassword_MouseLeave;

            // Cancel Button
            btnCancel = new Button
            {
                Text = "Cancel",
                Location = new Point(220, 430),
                Size = new Size(180, 40),
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                BackColor = Color.FromArgb(231, 76, 60),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.Click += BtnCancel_Click;
            btnCancel.MouseEnter += BtnCancel_MouseEnter;
            btnCancel.MouseLeave += BtnCancel_MouseLeave;

            // Add controls to panel
            panelMain.Controls.AddRange(new Control[] {
                lblTitle, lblInfo, lblCurrentPassword, txtCurrentPassword, chkShowCurrentPassword,
                lblNewPassword, txtNewPassword, chkShowNewPassword,
                lblConfirmPassword, txtConfirmPassword, chkShowConfirmPassword,
                btnChangePassword, btnCancel
            });

            // Add panel to form
            this.Controls.Add(panelMain);
        }

        private void BtnChangePassword_Click(object sender, EventArgs e)
        {
            // Validate current password
            if (string.IsNullOrWhiteSpace(txtCurrentPassword.Text))
            {
                MessageBox.Show("Please enter your current password.",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCurrentPassword.Focus();
                return;
            }

            // Verify current password
            if (!BCrypt.Net.BCrypt.Verify(txtCurrentPassword.Text, currentUser.PasswordHash))
            {
                MessageBox.Show("Current password is incorrect.",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtCurrentPassword.Focus();
                return;
            }

            // Validate new password
            if (string.IsNullOrWhiteSpace(txtNewPassword.Text))
            {
                MessageBox.Show("Please enter a new password.",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNewPassword.Focus();
                return;
            }

            if (txtNewPassword.Text.Length < 6)
            {
                MessageBox.Show("New password must be at least 6 characters long.",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNewPassword.Focus();
                return;
            }

            // Check if new password is same as current
            if (txtNewPassword.Text == txtCurrentPassword.Text)
            {
                MessageBox.Show("New password must be different from current password.",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNewPassword.Focus();
                return;
            }

            // Validate confirm password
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
                        // Update password
                        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(txtNewPassword.Text);
                        user.LastPasswordChangeAt = DateTime.UtcNow;
                        // Clear the MustChangePassword flag
                        user.MustChangePassword = false;
                        context.SaveChanges();

                        // Update current user object
                        currentUser.PasswordHash = user.PasswordHash;
                        currentUser.LastPasswordChangeAt = user.LastPasswordChangeAt;
                        currentUser.MustChangePassword = false;

                        MessageBox.Show("Password changed successfully!",
                            "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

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

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show(
                "Password change is required to continue. Are you sure you want to cancel?",
                "Confirm Cancel",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                this.DialogResult = DialogResult.Cancel;
                this.Close();
            }
        }

        private void TxtField_Enter(object sender, EventArgs e)
        {
            if (sender is TextBox textBox)
            {
                textBox.BackColor = Color.FromArgb(240, 240, 240);
            }
        }

        private void TxtField_Leave(object sender, EventArgs e)
        {
            if (sender is TextBox textBox)
            {
                textBox.BackColor = Color.White;
            }
        }

        private void ChkShowCurrentPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtCurrentPassword.PasswordChar = chkShowCurrentPassword.Checked ? '\0' : '●';
        }

        private void ChkShowNewPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtNewPassword.PasswordChar = chkShowNewPassword.Checked ? '\0' : '●';
        }

        private void ChkShowConfirmPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtConfirmPassword.PasswordChar = chkShowConfirmPassword.Checked ? '\0' : '●';
        }

        private void BtnChangePassword_MouseEnter(object sender, EventArgs e)
        {
            btnChangePassword.BackColor = Color.FromArgb(39, 174, 96);
        }

        private void BtnChangePassword_MouseLeave(object sender, EventArgs e)
        {
            btnChangePassword.BackColor = Color.FromArgb(46, 204, 113);
        }

        private void BtnCancel_MouseEnter(object sender, EventArgs e)
        {
            btnCancel.BackColor = Color.FromArgb(192, 57, 43);
        }

        private void BtnCancel_MouseLeave(object sender, EventArgs e)
        {
            btnCancel.BackColor = Color.FromArgb(231, 76, 60);
        }
    }
}
