using System;
using System.Windows.Forms;
using SocialMediaDSA_Project.BL;
using SocialMediaDSA_Project.DL; 

namespace SocialMediaDSA_Project.UI
{
    public partial class PostWidget : UserControl
    {
        private PostNode _post; 
        private PostDL _postDL = new PostDL();
        public event EventHandler<int> PostDeleted;
        public event EventHandler<int> PostLiked;
        private int _currentUserId;

        public PostWidget()
        {
            InitializeComponent();
        }

        public void SetData(PostNode post, int userId)
        {
            _post = post;
            _currentUserId = userId; 

            lblAuthor.Text = post.AuthorName;
            lblContent.Text = post.Content;
            lblLikes.Text = "Likes: " + post.LikeCount;

        }
        // Add Event
        //public event EventHandler<int> PostLiked;

        private void btnLike_Click(object sender, EventArgs e)
        {
            // PASS THE ID HERE
            _postDL.LikePost(_post.PostID, _currentUserId);

            _post.LikeCount++;
            lblLikes.Text = "Likes: " + _post.LikeCount;
            btnLike.Enabled = false;

            PostLiked?.Invoke(this, _post.PostID);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            // Update Database
            _postDL.DeletePost(_post.PostID);

            // Remove this widget from the screen
            this.Parent.Controls.Remove(this);

            MessageBox.Show("Post Deleted.");
        }

        private void lblLikes_Click(object sender, EventArgs e)
        {

        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            // Ask user for new text using a simple Input Box logic
            string currentContent = _post.Content;


            // CREATE A SIMPLE EDIT FORM ON THE FLY
            Form editForm = new Form();
            editForm.Width = 400; editForm.Height = 200;
            editForm.Text = "Edit Post";
            editForm.StartPosition = FormStartPosition.CenterParent;

            TextBox txtEdit = new TextBox() { Left = 10, Top = 10, Width = 360, Height = 100, Multiline = true, Text = currentContent };
            Button btnSave = new Button() { Text = "Save", Left = 280, Top = 120, DialogResult = DialogResult.OK };

            editForm.Controls.Add(txtEdit);
            editForm.Controls.Add(btnSave);
            editForm.AcceptButton = btnSave;

            if (editForm.ShowDialog() == DialogResult.OK)
            {
                string newText = txtEdit.Text;

                // Update Database
                _postDL.EditPost(_post.PostID, newText);

                // Update UI
                _post.Content = newText;
                lblContent.Text = newText;

                MessageBox.Show("Post Updated!");
            }
        }

        private void btnComment_Click(object sender, EventArgs e)
        {
            // Create a simple input form
            Form commentForm = new Form();
            commentForm.Width = 400; commentForm.Height = 200;
            commentForm.Text = "Write a Comment";
            commentForm.StartPosition = FormStartPosition.CenterParent;

            Label lblInfo = new Label() { Left = 10, Top = 10, Text = "Replying to " + _post.AuthorName + ":" };
            TextBox txtComment = new TextBox() { Left = 10, Top = 40, Width = 360, Height = 80, Multiline = true };
            Button btnSend = new Button() { Text = "Send", Left = 280, Top = 130, DialogResult = DialogResult.OK };

            commentForm.Controls.Add(lblInfo);
            commentForm.Controls.Add(txtComment);
            commentForm.Controls.Add(btnSend);
            commentForm.AcceptButton = btnSend;

            // Show it and wait for user input
            if (commentForm.ShowDialog() == DialogResult.OK)
            {
                string commentText = txtComment.Text;
                if (!string.IsNullOrWhiteSpace(commentText))
                {

                    _postDL.AddComment(_post.PostID, 1, commentText);

                    MessageBox.Show("Comment Sent!");
                }
            }
        }

        private void lblContent_Click(object sender, EventArgs e)
        {

        }
    }
}