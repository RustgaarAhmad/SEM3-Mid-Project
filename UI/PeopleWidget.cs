//using System;
//using System.Windows.Forms;
//using SocialMediaDSA_Project.BL;
//using SocialMediaDSA_Project.DL;

//namespace SocialMediaDSA_Project.UI
//{
//    public partial class PeopleWidget : UserControl
//    {
//        private UserNode _user;
//        private int _currentUserId;
//        private UserDL _userDL = new UserDL();

//        public PeopleWidget()
//        {
//            InitializeComponent();
//        }

//        public void SetData(UserNode user, int currentUserId)
//        {
//            _user = user;
//            _currentUserId = currentUserId;
//            lblName.Text = user.FullName + " (@" + user.Username + ")";
//        }

//        private void btnAdd_Click(object sender, EventArgs e)
//        {
//            bool success = _userDL.SendFriendRequest(_currentUserId, _user.UserID);
//            if (success)
//            {
//                btnAdd.Text = "Sent";
//                btnAdd.Enabled = false;
//                btnAdd.BackColor = System.Drawing.Color.Gray;
//                MessageBox.Show("Request Sent!");
//            }
//        }
//    }
//}