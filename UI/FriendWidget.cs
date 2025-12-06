using System;
using System.Drawing; 
using System.Windows.Forms;
using SocialMediaDSA_Project.BL;
using SocialMediaDSA_Project.DL;

namespace SocialMediaDSA_Project.UI
{
    public partial class FriendWidget : UserControl
    {
        private UserNode _user;
        private int _currentUserId;
        private UserDL _userDL = new UserDL();

        public FriendWidget()
        {
            InitializeComponent();
        }

        public void SetData(UserNode user, int currentUserId, bool isRequest = false)
        {
            _user = user;
            _currentUserId = currentUserId;

            lblName.Text = user.FullName + " (@" + user.Username + ")";
            lblBio.Text = user.Bio;

            // Toggle Buttons based on context
            if (isRequest)
            {
                btnAccept.Visible = true;
                btnReject.Visible = true;
            }
            else
            {
                btnAccept.Visible = false;
                btnReject.Visible = false;
            }
        }

        private void btnAccept_Click(object sender, EventArgs e)
        {
            _userDL.RespondToRequest(_user.UserID, _currentUserId, true);

            MessageBox.Show("You are now friends with " + _user.FullName + "!");

            btnAccept.Visible = false;
            btnReject.Visible = false;
        }

        private void btnReject_Click(object sender, EventArgs e)
        {
            _userDL.RespondToRequest(_user.UserID, _currentUserId, false);

            MessageBox.Show("Request removed.");

            this.Parent.Controls.Remove(this);
        }

        private void FriendWidget_Load(object sender, EventArgs e)
        {

        }
    }
}