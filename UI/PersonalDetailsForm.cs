using System;
using System.Windows.Forms;
using SocialMediaDSA_Project.DL;
using SocialMediaDSA_Project.BL;

namespace SocialMediaDSA_Project.UI
{
    public partial class PersonalDetailsForm : Form
    {
        private int _userId;
        private UserDL _userDL = new UserDL();

        public PersonalDetailsForm(int userId)
        {
            InitializeComponent();
            _userId = userId;
            LoadCurrentDetails();
        }

        private void LoadCurrentDetails()
        {
           
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string newName = txtName.Text.Trim();
            string newBio = txtBio.Text.Trim();
            string newPass = txtPass.Text.Trim();

            if (string.IsNullOrEmpty(newName))
            {
                MessageBox.Show("Name cannot be empty.");
                return;
            }

            // Call Data Layer to Update (You need to add this method to UserDL next!)
            bool success = _userDL.UpdateUser(_userId, newName, newBio, newPass);

            if (success)
            {
                MessageBox.Show("Profile Updated Successfully!");
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("Error updating profile.");
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void pnlMain_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}