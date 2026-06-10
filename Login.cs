using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GYM_MS_powerGYM
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
            txtPassword.UseSystemPasswordChar = true;
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            // Prompt the user for confirmation before exiting
            DialogResult result = MessageBox.Show(
                "Are you sure you want to exit?",
                "Confirm Exit",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            // Exit the application if the user confirms
            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void showPassword_CheckedChanged(object sender, EventArgs e)
        {
            if (showPassword.Checked)
            {
                txtPassword.UseSystemPasswordChar = false;
            }
            else
            {
                txtPassword.UseSystemPasswordChar = true;
            }
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            // Case-insensitive username check
            if (string.Equals(username, "Admin", StringComparison.OrdinalIgnoreCase) && password == "1234")
            {
                Dashboard dashboard = new Dashboard();
                this.Hide();
                dashboard.Show();
                MessageBox.Show("Login successful!");
            }
            else
            {
                MessageBox.Show("Incorrect username or password. Please try again.");

                // Clear inputs securely
                txtUsername.Clear();
                txtPassword.Clear();

                // Set focus to username field for retry
                txtUsername.Focus();
            }
        }
    }
}
