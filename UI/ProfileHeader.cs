using System;
using System.Drawing;
using System.Windows.Forms;
using SocialMediaDSA_Project.BL;

namespace SocialMediaDSA_Project.UI
{
    public partial class ProfileHeader : UserControl
    {
        public Button btnEdit; 
        // Public so Dashboard can access it

        public ProfileHeader(UserNode user)
        {
            InitializeComponent();
            SetupData(user);
        }

        private void SetupData(UserNode user)
        {
            this.Size = new Size(600, 180);
            this.BackColor = Color.White;

            Label lblName = new Label() { Text = user.FullName, Font = new Font("Segoe UI", 16, FontStyle.Bold), Location = new Point(20, 20), AutoSize = true };
            Label lblUser = new Label() { Text = "@" + user.Username, Font = new Font("Segoe UI", 10, FontStyle.Regular), ForeColor = Color.Gray, Location = new Point(22, 50), AutoSize = true };
            Label lblBio = new Label() { Text = user.Bio, Font = new Font("Segoe UI", 11, FontStyle.Italic), Location = new Point(20, 80), AutoSize = true, MaximumSize = new Size(550, 0) };

            btnEdit = new Button() { Text = "Edit Profile", Location = new Point(20, 130), Size = new Size(100, 35), BackColor = Color.LightGray, FlatStyle = FlatStyle.Flat };

            this.Controls.Add(lblName);
            this.Controls.Add(lblUser);
            this.Controls.Add(lblBio);
            this.Controls.Add(btnEdit);
        }

    }
}