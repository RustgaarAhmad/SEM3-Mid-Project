using System;
using System.Collections.Generic; 
using System.Drawing;
using System.Windows.Forms;
using SocialMediaDSA_Project.BL;
using SocialMediaDSA_Project.DL;

namespace SocialMediaDSA_Project.UI
{
    public partial class Dashboard : Form
    {
        private Stack<string> _navigationStack = new Stack<string>(); 
        private Stack<ActionNode> _actionStack = new Stack<ActionNode>();

        private int _currentUserId;
        private PostDL _postDL = new PostDL();
        private FeedQueue _feedQueue;

        private string _currentSortMode = "LATEST";

        public Dashboard(int userId)
        {
            InitializeComponent();
            _currentUserId = userId;

            LoadFeed();

            btnBack.Enabled = false;
            btnUndo.Enabled = false;
        }

        private void LoadFeed()
        {
            flowFeed.Controls.Clear();

            // Fetch the Queue from Database using the current sort mode
            _feedQueue = _postDL.LoadGlobalFeed(_currentSortMode);

            PostNode current = _feedQueue.Front;

            while (current != null)
            {
                PostWidget widget = new PostWidget();
                widget.SetData(current, _currentUserId);
                widget.PostDeleted += Widget_PostDeleted;
                widget.PostLiked += Widget_PostLiked;

                flowFeed.Controls.Add(widget);
                current = current.Next;
            }
        }

        private void btnLatest_Click(object sender, EventArgs e)
        {
            Navigate("HOME"); 
            _currentSortMode = "LATEST";
            LoadFeed();
        }

        private void btnTrending_Click(object sender, EventArgs e)
        {
            Navigate("HOME"); 
            _currentSortMode = "TRENDING";
            LoadFeed();
        }

        private void btnShowFriends_Click(object sender, EventArgs e)
        {
            Navigate("FRIENDS"); 
            _currentSortMode = "FRIENDS";

            flowFeed.Controls.Clear();  

            UserDL userDL = new UserDL();
            UserLinkedList friendList = userDL.LoadFriends(_currentUserId);

            UserNode current = friendList.Head;

            if (current == null)
            {
                MessageBox.Show("You have no friends added yet.");
                return;
            }

            while (current != null)
            {
                FriendWidget widget = new FriendWidget();
                widget.SetData(current, _currentUserId, false); 
                flowFeed.Controls.Add(widget);
                current = current.Next;
            }
        }


        private void btnPost_Click(object sender, EventArgs e)
        {
            string content = txtContent.Text;

            if (string.IsNullOrWhiteSpace(content))
            {
                MessageBox.Show("Text is empty!");
                return;
            }

            bool success = _postDL.CreatePost(_currentUserId, content);

            if (success)
            {
                MessageBox.Show("Posted successfully!");
                txtContent.Clear();

                if (_currentSortMode != "FRIENDS")
                {
                    LoadFeed();
                }
            }
            else
            {
                MessageBox.Show("Error creating post.");
            }
        }


        // Helper: Saves current state before moving
        //private void Navigate(string toPage)
        //{
        //    if (_currentSortMode == "LATEST") _navigationStack.Push("HOME_LATEST");
        //    else if (_currentSortMode == "TRENDING") _navigationStack.Push("HOME_TRENDING");
        //    else if (_currentSortMode == "FRIENDS") _navigationStack.Push("FRIENDS");

        //    btnBack.Enabled = true;
        //}

        private void Navigate(string toPage)
        {
            if (_currentSortMode == "LATEST") _navigationStack.Push("HOME_LATEST");
            else if (_currentSortMode == "TRENDING") _navigationStack.Push("HOME_TRENDING");
            else if (_currentSortMode == "FRIENDS") _navigationStack.Push("FRIENDS");
            else if (_currentSortMode == "PROFILE") _navigationStack.Push("PROFILE"); // <--- Add this

            btnBack.Enabled = true;
        }

        //private void btnBack_Click(object sender, EventArgs e)
        //{
        //    if (_navigationStack.Count > 0)
        //    {
        //        string previousPage = _navigationStack.Pop();

        //        if (previousPage == "HOME_LATEST")
        //        {
        //            _currentSortMode = "LATEST";
        //            LoadFeed();
        //        }
        //        else if (previousPage == "HOME_TRENDING")
        //        {
        //            _currentSortMode = "TRENDING";
        //            LoadFeed();
        //        }
        //        else if (previousPage == "FRIENDS")
        //        {

        //            _currentSortMode = "FRIENDS";
        //            flowFeed.Controls.Clear();
        //            UserDL userDL = new UserDL();
        //            UserLinkedList friendList = userDL.LoadFriends(_currentUserId);
        //            UserNode current = friendList.Head;
        //            while (current != null)
        //            {
        //                FriendWidget widget = new FriendWidget();
        //                // Pass the user ID and 'false' (because this is the Friend List, not a Request)
        //                widget.SetData(current, _currentUserId, false); flowFeed.Controls.Add(widget);
        //                current = current.Next;
        //            }
        //        }
        //    }

        //    if (_navigationStack.Count == 0)
        //    {
        //        btnBack.Enabled = false;
        //    }


        //}

        private void btnBack_Click(object sender, EventArgs e)
        {
            if (_navigationStack.Count > 0)
            {
                string previousPage = _navigationStack.Pop();

                if (previousPage == "HOME_LATEST")
                {
                    _currentSortMode = "LATEST";
                    LoadFeed();
                }
                else if (previousPage == "HOME_TRENDING")
                {
                    _currentSortMode = "TRENDING";
                    LoadFeed();
                }
                else if (previousPage == "FRIENDS")
                {
                    _currentSortMode = "FRIENDS";
                    flowFeed.Controls.Clear();
                    UserDL userDL = new UserDL();
                    UserLinkedList friendList = userDL.LoadFriends(_currentUserId);
                    UserNode current = friendList.Head;
                    while (current != null)
                    {
                        FriendWidget widget = new FriendWidget();
                        widget.SetData(current, _currentUserId, false);
                        flowFeed.Controls.Add(widget);
                        current = current.Next;
                    }
                }
                // Handle Profile Page
                else if (previousPage == "PROFILE")
                {
                    LoadProfileScreen();
                }
                else if (previousPage == "REQUESTS")
                {
                    _currentSortMode = "REQUESTS";
                    flowFeed.Controls.Clear();
                    UserDL userDL = new UserDL();
                    UserLinkedList reqList = userDL.GetPendingRequests(_currentUserId);

                    UserNode current = reqList.Head;
                    while (current != null)
                    {
                        FriendWidget widget = new FriendWidget();
                        widget.SetData(current, _currentUserId, true); 
                        flowFeed.Controls.Add(widget);
                        current = current.Next;
                    }
                }
            }

            if (_navigationStack.Count == 0)
            {
                btnBack.Enabled = false;
            }
        }


        private void Widget_PostDeleted(object sender, int postId)
        {
            _actionStack.Push(new ActionNode("DELETE", postId));
            UpdateUndoButton();
        }

        private void Widget_PostLiked(object sender, int postId)
        {
            _actionStack.Push(new ActionNode("LIKE", postId));
            UpdateUndoButton();
        }

        private void UpdateUndoButton()
        {
            btnUndo.Text = "↶ Undo (" + _actionStack.Count + ")";
            btnUndo.Enabled = true;
        }

        private void btnUndo_Click(object sender, EventArgs e)
        {
            if (_actionStack.Count == 0) return;

            // Pop last action
            ActionNode lastAction = _actionStack.Pop();

            // Reverse it
            if (lastAction.ActionType == "DELETE")
            {
                _postDL.UndoDelete(lastAction.PostID);
                MessageBox.Show("Restored deleted post!");
            }
            else if (lastAction.ActionType == "LIKE")
            {
                _postDL.UnlikePost(lastAction.PostID);
                MessageBox.Show("Un-liked post!");
            }

            if (_currentSortMode != "FRIENDS") LoadFeed();

            if (_actionStack.Count > 0)
                btnUndo.Text = "↶ Undo (" + _actionStack.Count + ")";
            else
            {
                btnUndo.Text = "↶ Undo";
                btnUndo.Enabled = false;
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string keyword = txtSearch.Text.Trim();

            if (string.IsNullOrEmpty(keyword))
            {
                MessageBox.Show("Showing all posts.");
                _currentSortMode = "LATEST";
                LoadFeed();
                return;
            }

            flowFeed.Controls.Clear();

            _feedQueue = _postDL.SearchPosts(keyword, _currentUserId);
            if (_feedQueue.IsEmpty())
            {
                MessageBox.Show("No posts found matching '" + keyword + "'");
                LoadFeed();
                return;
            }

            PostNode current = _feedQueue.Front;
            while (current != null)
            {
                PostWidget widget = new PostWidget();
                widget.SetData(current, _currentUserId);
                // Re-attach listeners so you can like/delete searched posts
                widget.PostDeleted += Widget_PostDeleted;
                widget.PostLiked += Widget_PostLiked;

                flowFeed.Controls.Add(widget);
                current = current.Next;
            }
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            // 1. Confirm the action (Optional but professional)
            DialogResult result = MessageBox.Show("Are you sure you want to log out?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                // 2. Restart the entire application
                // This closes Dashboard, clears all variables, and launches LoginForm again.
                Application.Restart();

                // 3. Ensure the current thread stops
                Environment.Exit(0);
            }
        }

        //private void btnProfile_Click(object sender, EventArgs e)
        //{
        //    // Open the Personal Details Form
        //    PersonalDetailsForm form = new PersonalDetailsForm(_currentUserId);

        //    // Wait for user to save or cancel
        //    if (form.ShowDialog() == DialogResult.OK)
        //    {
        //        // If they saved changes, refresh the feed (so new name shows up)
        //        LoadFeed();
        //        MessageBox.Show("Dashboard updated with new details.");
        //    }
        //}

        private void btnProfile_Click(object sender, EventArgs e)
        {
            Navigate("PROFILE"); 
            LoadProfileScreen();
        }

        private void LoadProfileScreen()
        {
            _currentSortMode = "PROFILE";
            flowFeed.Controls.Clear();

            // Get User Data
            UserDL userDL = new UserDL();
            UserNode myProfile = userDL.GetUserProfile(_currentUserId);

            if (myProfile != null)
            {
                // Add Header
                ProfileHeader header = new ProfileHeader(myProfile);
                // Link the Edit Button inside the header to the Edit Form
                header.btnEdit.Click += (s, args) =>
                {
                    PersonalDetailsForm form = new PersonalDetailsForm(_currentUserId);
                    if (form.ShowDialog() == DialogResult.OK) LoadProfileScreen(); // Refresh after edit
                };
                flowFeed.Controls.Add(header);
            }

            // Get My Posts
            FeedQueue myPosts = _postDL.GetUserPosts(_currentUserId);
            PostNode current = myPosts.Front;

            if (current == null)
            {
                Label lblEmpty = new Label() { Text = "No posts yet.", AutoSize = true, Padding = new Padding(20) };
                flowFeed.Controls.Add(lblEmpty);
            }

            while (current != null)
            {
                PostWidget widget = new PostWidget();
                widget.SetData(current, _currentUserId);

                // Attach listeners (So you can delete your own posts)
                widget.PostDeleted += Widget_PostDeleted;
                widget.PostLiked += Widget_PostLiked;

                flowFeed.Controls.Add(widget);
                current = current.Next;
            }
        }

        private void btnRequests_Click(object sender, EventArgs e)
        {
            Navigate("REQUESTS"); 
            _currentSortMode = "REQUESTS";

            flowFeed.Controls.Clear();
            UserDL userDL = new UserDL();

            // 1. FETCH PENDING REQUESTS (Not Friends)
            UserLinkedList reqList = userDL.GetPendingRequests(_currentUserId);

            UserNode current = reqList.Head;

            if (current == null)
            {
                MessageBox.Show("No pending friend requests.");
                return;
            }

            while (current != null)
            {
                FriendWidget widget = new FriendWidget();
                widget.SetData(current, _currentUserId, true);

                flowFeed.Controls.Add(widget);
                current = current.Next;
            }
        }

        private void btnAddFriend_Click(object sender, EventArgs e)
        {
            Form prompt = new Form()
            {
                Width = 400,
                Height = 200,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                Text = "Add New Friend",
                StartPosition = FormStartPosition.CenterParent
            };

            Label textLabel = new Label() { Left = 20, Top = 20, Text = "Enter Username to Add:", AutoSize = true };
            TextBox inputBox = new TextBox() { Left = 20, Top = 50, Width = 340 };
            Button confirmation = new Button() { Text = "Send Request", Left = 260, Width = 100, Top = 100, DialogResult = DialogResult.OK };

            prompt.Controls.Add(textLabel);
            prompt.Controls.Add(inputBox);
            prompt.Controls.Add(confirmation);
            prompt.AcceptButton = confirmation;

            // Show the dialog
            if (prompt.ShowDialog() == DialogResult.OK)
            {
                string username = inputBox.Text.Trim();
                if (string.IsNullOrEmpty(username)) return;

                UserDL userDL = new UserDL();

                // Check if user exists
                UserNode foundUser = userDL.FindUserByUsername(username);

                if (foundUser == null)
                {
                    MessageBox.Show("User not found.");
                    return;
                }

                if (foundUser.UserID == _currentUserId)
                {
                    MessageBox.Show("You cannot add yourself!");
                    return;
                }

                // Send Request
                bool sent = userDL.SendFriendRequest(_currentUserId, foundUser.UserID);

                if (sent)
                {
                    MessageBox.Show($"Friend Request sent to {foundUser.FullName}!");
                }
                else
                {
                    MessageBox.Show("Request failed. You might already be friends or a request is pending.");
                }
            }
        }

        private void pnlCreatePost_Paint(object sender, PaintEventArgs e)
        {

        }

        private void flowFeed_Paint(object sender, PaintEventArgs e)
        {

        }

        //private void btnAddFriend_Click(object sender, EventArgs e)
        //{
        //    // Simply open the list
        //    AddFriendForm form = new AddFriendForm(_currentUserId);
        //    form.ShowDialog();
        //}

    }
}