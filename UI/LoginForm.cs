using System;
using System.Windows.Forms;
using SocialMediaDSA_Project.DL;
using SocialMediaDSA_Project.BL;

namespace SocialMediaDSA_Project.UI
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string user = txtUsername.Text;
            string pass = txtPassword.Text;

            UserDL userDL = new UserDL();

            // Call our Data Layer to check the database
            UserNode loggedInUser = userDL.Login(user, pass);

            if (loggedInUser != null)
            {
                MessageBox.Show("Welcome, " + loggedInUser.FullName + "!");

                // Open the Dashboard and pass the User ID
                Dashboard dashboard = new Dashboard(loggedInUser.UserID);
                dashboard.Show();

                // Hide this login form
                this.Hide();
            }
            else
            {
                MessageBox.Show("Invalid Username or Password.");
            }
        }

        private void btnSignup_Click(object sender, EventArgs e)
        {
            RegisterForm reg = new RegisterForm();
            reg.Show();
            this.Hide();
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {

        }
    }
}