using System;
using System.Windows.Forms;
using SocialMediaDSA_Project.DL;

namespace SocialMediaDSA_Project.UI
{
    public partial class RegisterForm : Form
    {
        public RegisterForm()
        {
            InitializeComponent();
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            // Validation
            if (txtUser.Text == "" || txtPass.Text == "")
            {
                MessageBox.Show("Username and Password are required.");
                return;
            }

            // Save to Database
            UserDL userDL = new UserDL();
            bool success = userDL.RegisterUser(txtUser.Text, txtPass.Text, txtName.Text, txtBio.Text);

            if (success)
            {
                MessageBox.Show("Account Created Successfully! Please Login.");

                // Go back to Login
                LoginForm login = new LoginForm();
                login.Show();
                this.Close();
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            LoginForm login = new LoginForm();
            login.Show();
            this.Close();
        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void RegisterForm_Load(object sender, EventArgs e)
        {

        }
    }
}