namespace GenralProg.Forms.Admin
{
    partial class AdminForm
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
           // lblWelcome = new Label();
            btnLogout = new Button();
            txtUserName = new TextBox();
            lblUserName = new Label();
            btnDeleteUser = new Button();
            btnCreateUser = new Button();
            btnChangePassword = new Button();
            btnResetPassword = new Button();
            panelHeader = new Panel();
            lblAdminPanel = new Label();
            panelLeft = new Panel();
            lblUserManagement = new Label();
            panelRight = new Panel();
            lblAccountManagement = new Label();
            panelHeader.SuspendLayout();
            panelLeft.SuspendLayout();
            panelRight.SuspendLayout();
            SuspendLayout();
            // 
            // lblWelcome
            // 
            /*lblWelcome.AutoSize = true;
            lblWelcome.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblWelcome.ForeColor = Color.White;
            lblWelcome.Location = new Point(22, 20);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(0, 31);
            lblWelcome.TabIndex = 0;*/
            // 
            // btnLogout
            // 
            btnLogout.BackColor = Color.FromArgb(231, 76, 60);
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLogout.ForeColor = Color.White;
            btnLogout.Location = new Point(40, 320);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(340, 45);
            btnLogout.TabIndex = 2;
            btnLogout.Text = "LOGOUT";
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += btnLogout_Click;
            // 
            // txtUserName
            // 
            txtUserName.BackColor = Color.White;
            txtUserName.BorderStyle = BorderStyle.FixedSingle;
            txtUserName.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtUserName.ForeColor = Color.FromArgb(64, 64, 64);
            txtUserName.Location = new Point(40, 120);
            txtUserName.Name = "txtUserName";
            txtUserName.Size = new Size(340, 30);
            txtUserName.TabIndex = 3;
            // 
            // lblUserName
            // 
            lblUserName.AutoSize = true;
            lblUserName.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblUserName.ForeColor = Color.FromArgb(64, 64, 64);
            lblUserName.Location = new Point(40, 90);
            lblUserName.Name = "lblUserName";
            lblUserName.Size = new Size(155, 23);
            lblUserName.TabIndex = 4;
            lblUserName.Text = "Search User Name:";
            // 
            // btnDeleteUser
            // 
            btnDeleteUser.BackColor = Color.FromArgb(231, 76, 60);
            btnDeleteUser.FlatAppearance.BorderSize = 0;
            btnDeleteUser.FlatStyle = FlatStyle.Flat;
            btnDeleteUser.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDeleteUser.ForeColor = Color.White;
            btnDeleteUser.Location = new Point(40, 180);
            btnDeleteUser.Name = "btnDeleteUser";
            btnDeleteUser.Size = new Size(340, 45);
            btnDeleteUser.TabIndex = 5;
            btnDeleteUser.Text = "DELETE USER";
            btnDeleteUser.UseVisualStyleBackColor = false;
            btnDeleteUser.Click += btnDeleteUser_Click;
            // 
            // btnCreateUser
            // 
            btnCreateUser.BackColor = Color.FromArgb(52, 152, 219);
            btnCreateUser.FlatAppearance.BorderSize = 0;
            btnCreateUser.FlatStyle = FlatStyle.Flat;
            btnCreateUser.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCreateUser.ForeColor = Color.White;
            btnCreateUser.Location = new Point(40, 90);
            btnCreateUser.Name = "btnCreateUser";
            btnCreateUser.Size = new Size(340, 45);
            btnCreateUser.TabIndex = 6;
            btnCreateUser.Text = "CREATE NEW USER";
            btnCreateUser.UseVisualStyleBackColor = false;
            btnCreateUser.Click += btnCreateUser_Click;
            // 
            // btnChangePassword
            // 
            btnChangePassword.BackColor = Color.FromArgb(155, 89, 182);
            btnChangePassword.FlatAppearance.BorderSize = 0;
            btnChangePassword.FlatStyle = FlatStyle.Flat;
            btnChangePassword.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnChangePassword.ForeColor = Color.White;
            btnChangePassword.Location = new Point(40, 160);
            btnChangePassword.Name = "btnChangePassword";
            btnChangePassword.Size = new Size(340, 45);
            btnChangePassword.TabIndex = 7;
            btnChangePassword.Text = "CHANGE PASSWORD";
            btnChangePassword.UseVisualStyleBackColor = false;
            btnChangePassword.Click += btnChangePassword_Click;
            // 
            // btnResetPassword
            // 
            btnResetPassword.BackColor = Color.FromArgb(243, 156, 18);
            btnResetPassword.FlatAppearance.BorderSize = 0;
            btnResetPassword.FlatStyle = FlatStyle.Flat;
            btnResetPassword.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnResetPassword.ForeColor = Color.White;
            btnResetPassword.Location = new Point(40, 240);
            btnResetPassword.Name = "btnResetPassword";
            btnResetPassword.Size = new Size(340, 45);
            btnResetPassword.TabIndex = 8;
            btnResetPassword.Text = "RESET PASSWORD TO DEFAULT";
            btnResetPassword.UseVisualStyleBackColor = false;
            btnResetPassword.Click += btnResetPassword_Click;
            // 
            // panelHeader
            // 
            panelHeader.BackColor = Color.FromArgb(52, 73, 94);
            panelHeader.Controls.Add(lblAdminPanel);
            //panelHeader.Controls.Add(lblWelcome);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(0, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(1000, 84);
            panelHeader.TabIndex = 9;
            // 
            // lblAdminPanel
            // 
            lblAdminPanel.AutoSize = true;
            lblAdminPanel.BackColor = Color.FromArgb(52, 73, 94);
            lblAdminPanel.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAdminPanel.ForeColor = Color.White;
            lblAdminPanel.Location = new Point(364, 15);
            lblAdminPanel.Name = "lblAdminPanel";
            lblAdminPanel.Size = new Size(0, 38);
            lblAdminPanel.TabIndex = 12;
            // 
            // panelLeft
            // 
            panelLeft.BackColor = Color.White;
            panelLeft.Controls.Add(lblUserManagement);
            panelLeft.Controls.Add(lblUserName);
            panelLeft.Controls.Add(txtUserName);
            panelLeft.Controls.Add(btnDeleteUser);
            panelLeft.Controls.Add(btnResetPassword);
            panelLeft.Controls.Add(btnLogout);
            panelLeft.Location = new Point(50, 120);
            panelLeft.Name = "panelLeft";
            panelLeft.Padding = new Padding(20);
            panelLeft.Size = new Size(400, 400);
            panelLeft.TabIndex = 10;
            // 
            // lblUserManagement
            // 
            lblUserManagement.AutoSize = true;
            lblUserManagement.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblUserManagement.ForeColor = Color.FromArgb(52, 73, 94);
            lblUserManagement.Location = new Point(40, 30);
            lblUserManagement.Name = "lblUserManagement";
            lblUserManagement.Size = new Size(180, 28);
            lblUserManagement.TabIndex = 9;
            lblUserManagement.Text = "User Management";
            // 
            // panelRight
            // 
            panelRight.BackColor = Color.White;
            panelRight.Controls.Add(lblAccountManagement);
            panelRight.Controls.Add(btnChangePassword);
            panelRight.Controls.Add(btnCreateUser);
            panelRight.Location = new Point(550, 120);
            panelRight.Name = "panelRight";
            panelRight.Padding = new Padding(20);
            panelRight.Size = new Size(400, 250);
            panelRight.TabIndex = 11;
            // 
            // lblAccountManagement
            // 
            lblAccountManagement.AutoSize = true;
            lblAccountManagement.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAccountManagement.ForeColor = Color.FromArgb(52, 73, 94);
            lblAccountManagement.Location = new Point(40, 30);
            lblAccountManagement.Name = "lblAccountManagement";
            lblAccountManagement.Size = new Size(213, 28);
            lblAccountManagement.TabIndex = 8;
            lblAccountManagement.Text = "Account Management";
            // 
            // AdminForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(236, 240, 241);
            ClientSize = new Size(1000, 600);
            Controls.Add(panelRight);
            Controls.Add(panelLeft);
            Controls.Add(panelHeader);
            Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ForeColor = Color.FromArgb(64, 64, 64);
            Name = "AdminForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Administration Panel - NasserProg";
            Load += AdminForm_Load;
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            panelLeft.ResumeLayout(false);
            panelLeft.PerformLayout();
            panelRight.ResumeLayout(false);
            panelRight.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

       // private Label lblWelcome;
        private Button btnLogout;
        private TextBox txtUserName;
        private Label lblUserName;
        private Button btnDeleteUser;
        private Button btnCreateUser;
        private Button btnChangePassword;
        private Button btnResetPassword;
        private Panel panelHeader;
        private Panel panelLeft;
        private Panel panelRight;
        private Label lblAdminPanel;
        private Label lblUserManagement;
        private Label lblAccountManagement;
    }
}