using System.Windows.Forms;
using GenralProg.Models;

namespace GenralProg.Forms.Admin
{
    public partial class ManagementForm : Form
    {
        private User currentUser;

        public ManagementForm(User user)
        {
            InitializeComponent();
            currentUser = user;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show(
                "Are you sure you want to Exit?",
                "Confirm Logout",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
    }
}
