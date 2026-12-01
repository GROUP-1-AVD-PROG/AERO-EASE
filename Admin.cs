using System;
using System.Drawing;
using System.Windows.Forms;

namespace AeroEase
{
    public partial class Admin : Form
    {
        private Label lblWelcome;
        private Button btnLogout;

        public Admin() : this("admin")
        {
        }

        public Admin(string username)
        {
            string currentUser = string.IsNullOrWhiteSpace(username) ? "admin" : username;

            Text = "AeroEase - Admin Portal";
            ClientSize = new Size(900, 550);
            StartPosition = FormStartPosition.CenterScreen;

            lblWelcome = new Label();
            lblWelcome.Text = "Welcome, " + currentUser + " (Admin)";
            lblWelcome.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblWelcome.AutoSize = true;
            lblWelcome.Location = new Point(40, 60);

            btnLogout = new Button();
            btnLogout.Text = "Logout";
            btnLogout.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnLogout.Size = new Size(100, 34);
            btnLogout.Location = new Point(40, 115);
            btnLogout.Click += BtnLogout_Click;

            Controls.Add(lblWelcome);
            Controls.Add(btnLogout);
        }

        private void BtnLogout_Click(object sender, EventArgs e)
        {
            Login loginForm = new Login();
            loginForm.StartPosition = FormStartPosition.CenterScreen;
            loginForm.FormClosed += (s, args) => Close();
            loginForm.Show();
            Hide();
        }
    }
}