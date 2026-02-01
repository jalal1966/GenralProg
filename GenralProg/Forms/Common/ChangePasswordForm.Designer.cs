namespace GenralProg.Forms.Admin
{
    partial class ChangePasswordForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblUsername = new Label();
            lblOldPassword = new Label();
            txtOldPassword = new TextBox();
            lblNewPassword = new Label();
            txtNewPassword = new TextBox();
            lblConfirmPassword = new Label();
            txtConfirmPassword = new TextBox();
            btnSave = new Button();
            btnCancel = new Button();
            panelHeader = new Panel();
            lblTitle = new Label();
            panelForm = new Panel();
            lblCurrentUser = new Label();
            chkShowOldPassword = new CheckBox();
            chkShowNewPassword = new CheckBox();
            chkShowConfirmPassword = new CheckBox();
            panelHeader.SuspendLayout();
            panelForm.SuspendLayout();
            SuspendLayout();
            // 
            // lblUsername
            // 
            lblUsername.AutoSize = true;
            lblUsername.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblUsername.ForeColor = Color.FromArgb(64, 64, 64);
            lblUsername.Location = new Point(40, 40);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(91, 23);
            lblUsername.TabIndex = 0;
            lblUsername.Text = "Username:";
            // 
            // lblOldPassword
            // 
            lblOldPassword.AutoSize = true;
            lblOldPassword.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblOldPassword.ForeColor = Color.FromArgb(64, 64, 64);
            lblOldPassword.Location = new Point(40, 93);
            lblOldPassword.Name = "lblOldPassword";
            lblOldPassword.Size = new Size(118, 23);
            lblOldPassword.TabIndex = 1;
            lblOldPassword.Text = "Old Password:";
            // 
            // txtOldPassword
            // 
            txtOldPassword.BackColor = Color.White;
            txtOldPassword.BorderStyle = BorderStyle.FixedSingle;
            txtOldPassword.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtOldPassword.ForeColor = Color.FromArgb(64, 64, 64);
            txtOldPassword.Location = new Point(40, 123);
            txtOldPassword.Name = "txtOldPassword";
            txtOldPassword.PasswordChar = '●';
            txtOldPassword.Size = new Size(350, 30);
            txtOldPassword.TabIndex = 1;
            txtOldPassword.Enter += txtField_Enter;
            txtOldPassword.Leave += txtField_Leave;
            // 
            // lblNewPassword
            // 
            lblNewPassword.AutoSize = true;
            lblNewPassword.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNewPassword.ForeColor = Color.FromArgb(64, 64, 64);
            lblNewPassword.Location = new Point(40, 183);
            lblNewPassword.Name = "lblNewPassword";
            lblNewPassword.Size = new Size(126, 23);
            lblNewPassword.TabIndex = 3;
            lblNewPassword.Text = "New Password:";
            // 
            // txtNewPassword
            // 
            txtNewPassword.BackColor = Color.White;
            txtNewPassword.BorderStyle = BorderStyle.FixedSingle;
            txtNewPassword.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtNewPassword.ForeColor = Color.FromArgb(64, 64, 64);
            txtNewPassword.Location = new Point(40, 213);
            txtNewPassword.Name = "txtNewPassword";
            txtNewPassword.PasswordChar = '●';
            txtNewPassword.Size = new Size(350, 30);
            txtNewPassword.TabIndex = 2;
            txtNewPassword.Enter += txtField_Enter;
            txtNewPassword.Leave += txtField_Leave;
            // 
            // lblConfirmPassword
            // 
            lblConfirmPassword.AutoSize = true;
            lblConfirmPassword.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblConfirmPassword.ForeColor = Color.FromArgb(64, 64, 64);
            lblConfirmPassword.Location = new Point(40, 273);
            lblConfirmPassword.Name = "lblConfirmPassword";
            lblConfirmPassword.Size = new Size(153, 23);
            lblConfirmPassword.TabIndex = 5;
            lblConfirmPassword.Text = "Confirm Password:";
            // 
            // txtConfirmPassword
            // 
            txtConfirmPassword.BackColor = Color.White;
            txtConfirmPassword.BorderStyle = BorderStyle.FixedSingle;
            txtConfirmPassword.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtConfirmPassword.ForeColor = Color.FromArgb(64, 64, 64);
            txtConfirmPassword.Location = new Point(40, 303);
            txtConfirmPassword.Name = "txtConfirmPassword";
            txtConfirmPassword.PasswordChar = '●';
            txtConfirmPassword.Size = new Size(350, 30);
            txtConfirmPassword.TabIndex = 3;
            txtConfirmPassword.Enter += txtField_Enter;
            txtConfirmPassword.Leave += txtField_Leave;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.FromArgb(46, 204, 113);
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(40, 410);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(170, 40);
            btnSave.TabIndex = 4;
            btnSave.Text = "SAVE CHANGES";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            btnSave.MouseEnter += btnSave_MouseEnter;
            btnSave.MouseLeave += btnSave_MouseLeave;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.FromArgb(231, 76, 60);
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCancel.ForeColor = Color.White;
            btnCancel.Location = new Point(220, 410);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(170, 40);
            btnCancel.TabIndex = 5;
            btnCancel.Text = "CANCEL";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            btnCancel.MouseEnter += btnCancel_MouseEnter;
            btnCancel.MouseLeave += btnCancel_MouseLeave;
            // 
            // panelHeader
            // 
            panelHeader.BackColor = Color.FromArgb(52, 73, 94);
            panelHeader.Controls.Add(lblTitle);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(0, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(600, 80);
            panelHeader.TabIndex = 9;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(40, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(245, 38);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Change Password";
            // 
            // panelForm
            // 
            panelForm.Anchor = AnchorStyles.None;
            panelForm.BackColor = Color.White;
            panelForm.Controls.Add(lblCurrentUser);
            panelForm.Controls.Add(lblUsername);
            panelForm.Controls.Add(btnCancel);
            panelForm.Controls.Add(lblOldPassword);
            panelForm.Controls.Add(btnSave);
            panelForm.Controls.Add(txtOldPassword);
            panelForm.Controls.Add(txtConfirmPassword);
            panelForm.Controls.Add(lblNewPassword);
            panelForm.Controls.Add(lblConfirmPassword);
            panelForm.Controls.Add(txtNewPassword);
            panelForm.Controls.Add(chkShowOldPassword);
            panelForm.Controls.Add(chkShowNewPassword);
            panelForm.Controls.Add(chkShowConfirmPassword);
            panelForm.Location = new Point(100, 100);
            panelForm.Name = "panelForm";
            panelForm.Size = new Size(430, 480);
            panelForm.TabIndex = 10;
            // 
            // lblCurrentUser
            // 
            lblCurrentUser.AutoSize = true;
            lblCurrentUser.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCurrentUser.ForeColor = Color.FromArgb(41, 128, 185);
            lblCurrentUser.Location = new Point(140, 40);
            lblCurrentUser.Name = "lblCurrentUser";
            lblCurrentUser.Size = new Size(99, 23);
            lblCurrentUser.TabIndex = 0;
            lblCurrentUser.Text = "[Username]";
            // 
            // chkShowOldPassword
            // 
            chkShowOldPassword.AutoSize = true;
            chkShowOldPassword.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            chkShowOldPassword.ForeColor = Color.FromArgb(64, 64, 64);
            chkShowOldPassword.Location = new Point(40, 158);
            chkShowOldPassword.Name = "chkShowOldPassword";
            chkShowOldPassword.Size = new Size(132, 24);
            chkShowOldPassword.TabIndex = 10;
            chkShowOldPassword.Text = "Show Password";
            chkShowOldPassword.UseVisualStyleBackColor = true;
            chkShowOldPassword.CheckedChanged += chkShowOldPassword_CheckedChanged;
            // 
            // chkShowNewPassword
            // 
            chkShowNewPassword.AutoSize = true;
            chkShowNewPassword.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            chkShowNewPassword.ForeColor = Color.FromArgb(64, 64, 64);
            chkShowNewPassword.Location = new Point(40, 248);
            chkShowNewPassword.Name = "chkShowNewPassword";
            chkShowNewPassword.Size = new Size(132, 24);
            chkShowNewPassword.TabIndex = 11;
            chkShowNewPassword.Text = "Show Password";
            chkShowNewPassword.UseVisualStyleBackColor = true;
            chkShowNewPassword.CheckedChanged += chkShowNewPassword_CheckedChanged;
            // 
            // chkShowConfirmPassword
            // 
            chkShowConfirmPassword.AutoSize = true;
            chkShowConfirmPassword.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            chkShowConfirmPassword.ForeColor = Color.FromArgb(64, 64, 64);
            chkShowConfirmPassword.Location = new Point(40, 338);
            chkShowConfirmPassword.Name = "chkShowConfirmPassword";
            chkShowConfirmPassword.Size = new Size(132, 24);
            chkShowConfirmPassword.TabIndex = 12;
            chkShowConfirmPassword.Text = "Show Password";
            chkShowConfirmPassword.UseVisualStyleBackColor = true;
            chkShowConfirmPassword.CheckedChanged += chkShowConfirmPassword_CheckedChanged;
            // 
            // ChangePasswordForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(236, 240, 241);
            ClientSize = new Size(600, 600);
            Controls.Add(panelForm);
            Controls.Add(panelHeader);
            Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ForeColor = Color.FromArgb(64, 64, 64);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "ChangePasswordForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Change Password - NasserProg";
            Load += ChangePasswordForm_Load;
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            panelForm.ResumeLayout(false);
            panelForm.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label lblUsername;
        private Label lblOldPassword;
        private TextBox txtOldPassword;
        private Label lblNewPassword;
        private TextBox txtNewPassword;
        private Label lblConfirmPassword;
        private TextBox txtConfirmPassword;
        private Button btnSave;
        private Button btnCancel;
        private Panel panelHeader;
        private Label lblTitle;
        private Panel panelForm;
        private Label lblCurrentUser;
        private CheckBox chkShowOldPassword;
        private CheckBox chkShowNewPassword;
        private CheckBox chkShowConfirmPassword;
    }
}