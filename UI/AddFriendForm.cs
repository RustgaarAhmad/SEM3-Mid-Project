using System;
using System.Windows.Forms;
using SocialMediaDSA_Project.DL;
using SocialMediaDSA_Project.BL;

namespace SocialMediaDSA_Project.UI
{
    public partial class AddFriendForm : Form
    {
        private int _currentUserId;
        private UserDL _userDL = new UserDL();
        private UserNode _foundUser;

        public AddFriendForm(int myId)
        {
            InitializeComponent();
            _currentUserId = myId;
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string username = txtSearch.Text.Trim();
            if (username == "") return;

            // 1. Find User
            _foundUser = _userDL.FindUserByUsername(username);

            if (_foundUser != null)
            {
                // 2. Don't allow adding yourself
                if (_foundUser.UserID == _currentUserId)
                {
                    MessageBox.Show("You cannot add yourself!");
                    pnlResult.Visible = false;
                    return;
                }

                // 3. Check if already friends
                bool alreadyConnected = _userDL.IsFriendOrRequested(_currentUserId, _foundUser.UserID);

                if (alreadyConnected)
                {
                    MessageBox.Show("You are already friends or a request is pending.");
                    pnlResult.Visible = false;
                    return;
                }

                // 4. Show Result
                lblResultName.Text = _foundUser.FullName;
                pnlResult.Visible = true;
            }
            else
            {
                MessageBox.Show("User not found.");
                pnlResult.Visible = false;
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            // Send Request
            bool success = _userDL.SendFriendRequest(_currentUserId, _foundUser.UserID);

            if (success)
            {
                MessageBox.Show("Friend Request Sent to " + _foundUser.FullName + "!");
                this.Close();
            }
            else
            {
                MessageBox.Show("Failed to send request.");
            }
        }

        private void AddFriendForm_Load(object sender, EventArgs e)
        {

        }
    }
}

//using System;
//using System.Windows.Forms;
//using SocialMediaDSA_Project.DL;
//using SocialMediaDSA_Project.BL;

//namespace SocialMediaDSA_Project.UI
//{
//    public partial class AddFriendForm : Form
//    {
//        private int _currentUserId;
//        private UserDL _userDL = new UserDL();

//        public AddFriendForm(int myId)
//        {
//            InitializeComponent();
//            _currentUserId = myId;
//            LoadPeople();
//        }

//        private void LoadPeople()
//        {
//            flowPeople.Controls.Clear();

//            // 1. Fetch Strangers
//            UserLinkedList strangers = _userDL.GetStrangers(_currentUserId);
//            UserNode current = strangers.Head;

//            if (current == null)
//            {
//                Label lbl = new Label() { Text = "No new people found.", AutoSize = true, Padding = new Padding(20) };
//                flowPeople.Controls.Add(lbl);
//                return;
//            }

//            // 2. Display them
//            while (current != null)
//            {
//                PeopleWidget widget = new PeopleWidget();
//                widget.SetData(current, _currentUserId);
//                flowPeople.Controls.Add(widget);
//                current = current.Next;
//            }
//        }
//    }
//}