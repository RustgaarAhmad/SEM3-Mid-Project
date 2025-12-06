namespace SocialMediaDSA_Project.UI
{
    partial class Dashboard
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.btnAddFriend = new System.Windows.Forms.Button();
            this.btnRequests = new System.Windows.Forms.Button();
            this.btnProfile = new System.Windows.Forms.Button();
            this.btnLogout = new System.Windows.Forms.Button();
            this.btnShowFriends = new System.Windows.Forms.Button();
            this.btnBack = new System.Windows.Forms.Button();
            this.lblLogo = new System.Windows.Forms.Label();
            this.pnlTopBar = new System.Windows.Forms.Panel();
            this.btnUndo = new System.Windows.Forms.Button();
            this.btnTrending = new System.Windows.Forms.Button();
            this.btnLatest = new System.Windows.Forms.Button();
            this.btnSearch = new System.Windows.Forms.Button();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.pnlCreatePost = new System.Windows.Forms.Panel();
            this.btnPost = new System.Windows.Forms.Button();
            this.txtContent = new System.Windows.Forms.TextBox();
            this.lblPostTitle = new System.Windows.Forms.Label();
            this.flowFeed = new System.Windows.Forms.FlowLayoutPanel();
            this.pnlSidebar.SuspendLayout();
            this.pnlTopBar.SuspendLayout();
            this.pnlCreatePost.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlSidebar
            // 
            this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.pnlSidebar.Controls.Add(this.btnAddFriend);
            this.pnlSidebar.Controls.Add(this.btnRequests);
            this.pnlSidebar.Controls.Add(this.btnProfile);
            this.pnlSidebar.Controls.Add(this.btnLogout);
            this.pnlSidebar.Controls.Add(this.btnShowFriends);
            this.pnlSidebar.Controls.Add(this.btnBack);
            this.pnlSidebar.Controls.Add(this.lblLogo);
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSidebar.Location = new System.Drawing.Point(0, 0);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Size = new System.Drawing.Size(248, 875);
            this.pnlSidebar.TabIndex = 0;
            // 
            // btnAddFriend
            // 
            this.btnAddFriend.FlatAppearance.BorderSize = 0;
            this.btnAddFriend.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddFriend.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.btnAddFriend.ForeColor = System.Drawing.Color.White;
            this.btnAddFriend.Location = new System.Drawing.Point(11, 350);
            this.btnAddFriend.Name = "btnAddFriend";
            this.btnAddFriend.Size = new System.Drawing.Size(225, 56);
            this.btnAddFriend.TabIndex = 6;
            this.btnAddFriend.Text = "➕ Add Friend";
            this.btnAddFriend.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnAddFriend.UseVisualStyleBackColor = true;
            this.btnAddFriend.Click += new System.EventHandler(this.btnAddFriend_Click);
            // 
            // btnRequests
            // 
            this.btnRequests.FlatAppearance.BorderSize = 0;
            this.btnRequests.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRequests.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.btnRequests.ForeColor = System.Drawing.Color.White;
            this.btnRequests.Location = new System.Drawing.Point(11, 225);
            this.btnRequests.Name = "btnRequests";
            this.btnRequests.Size = new System.Drawing.Size(225, 56);
            this.btnRequests.TabIndex = 0;
            this.btnRequests.Text = "🔔 Requests";
            this.btnRequests.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnRequests.UseVisualStyleBackColor = true;
            this.btnRequests.Click += new System.EventHandler(this.btnRequests_Click);
            // 
            // btnProfile
            // 
            this.btnProfile.FlatAppearance.BorderSize = 0;
            this.btnProfile.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnProfile.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.btnProfile.ForeColor = System.Drawing.Color.White;
            this.btnProfile.Location = new System.Drawing.Point(11, 288);
            this.btnProfile.Name = "btnProfile";
            this.btnProfile.Size = new System.Drawing.Size(225, 56);
            this.btnProfile.TabIndex = 1;
            this.btnProfile.Text = "👤 Edit Profile";
            this.btnProfile.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnProfile.UseVisualStyleBackColor = true;
            this.btnProfile.Click += new System.EventHandler(this.btnProfile_Click);
            // 
            // btnLogout
            // 
            this.btnLogout.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnLogout.FlatAppearance.BorderSize = 0;
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnLogout.ForeColor = System.Drawing.Color.IndianRed;
            this.btnLogout.Location = new System.Drawing.Point(0, 813);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(248, 62);
            this.btnLogout.TabIndex = 2;
            this.btnLogout.Text = "🚪 Sign Out";
            this.btnLogout.UseVisualStyleBackColor = true;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // btnShowFriends
            // 
            this.btnShowFriends.FlatAppearance.BorderSize = 0;
            this.btnShowFriends.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnShowFriends.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.btnShowFriends.ForeColor = System.Drawing.Color.White;
            this.btnShowFriends.Location = new System.Drawing.Point(11, 162);
            this.btnShowFriends.Name = "btnShowFriends";
            this.btnShowFriends.Size = new System.Drawing.Size(225, 56);
            this.btnShowFriends.TabIndex = 3;
            this.btnShowFriends.Text = "👥 Friends";
            this.btnShowFriends.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnShowFriends.UseVisualStyleBackColor = true;
            this.btnShowFriends.Click += new System.EventHandler(this.btnShowFriends_Click);
            // 
            // btnBack
            // 
            this.btnBack.FlatAppearance.BorderSize = 0;
            this.btnBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBack.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.btnBack.ForeColor = System.Drawing.Color.White;
            this.btnBack.Location = new System.Drawing.Point(11, 100);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(225, 56);
            this.btnBack.TabIndex = 4;
            this.btnBack.Text = "⬅ Back";
            this.btnBack.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnBack.UseVisualStyleBackColor = true;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // lblLogo
            // 
            this.lblLogo.AutoSize = true;
            this.lblLogo.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblLogo.ForeColor = System.Drawing.Color.White;
            this.lblLogo.Location = new System.Drawing.Point(22, 25);
            this.lblLogo.Name = "lblLogo";
            this.lblLogo.Size = new System.Drawing.Size(143, 48);
            this.lblLogo.TabIndex = 5;
            this.lblLogo.Text = "Xtreme";
            // 
            // pnlTopBar
            // 
            this.pnlTopBar.BackColor = System.Drawing.Color.White;
            this.pnlTopBar.Controls.Add(this.btnUndo);
            this.pnlTopBar.Controls.Add(this.btnTrending);
            this.pnlTopBar.Controls.Add(this.btnLatest);
            this.pnlTopBar.Controls.Add(this.btnSearch);
            this.pnlTopBar.Controls.Add(this.txtSearch);
            this.pnlTopBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTopBar.Location = new System.Drawing.Point(248, 0);
            this.pnlTopBar.Name = "pnlTopBar";
            this.pnlTopBar.Size = new System.Drawing.Size(1102, 75);
            this.pnlTopBar.TabIndex = 1;
            // 
            // btnUndo
            // 
            this.btnUndo.Enabled = false;
            this.btnUndo.FlatAppearance.BorderSize = 0;
            this.btnUndo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUndo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnUndo.ForeColor = System.Drawing.Color.DarkGreen;
            this.btnUndo.Location = new System.Drawing.Point(788, 18);
            this.btnUndo.Name = "btnUndo";
            this.btnUndo.Size = new System.Drawing.Size(112, 38);
            this.btnUndo.TabIndex = 0;
            this.btnUndo.Text = "↶ Undo";
            this.btnUndo.Click += new System.EventHandler(this.btnUndo_Click);
            // 
            // btnTrending
            // 
            this.btnTrending.FlatAppearance.BorderSize = 0;
            this.btnTrending.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTrending.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnTrending.ForeColor = System.Drawing.Color.OrangeRed;
            this.btnTrending.Location = new System.Drawing.Point(630, 18);
            this.btnTrending.Name = "btnTrending";
            this.btnTrending.Size = new System.Drawing.Size(135, 38);
            this.btnTrending.TabIndex = 1;
            this.btnTrending.Text = "Trending 🔥";
            this.btnTrending.Click += new System.EventHandler(this.btnTrending_Click);
            // 
            // btnLatest
            // 
            this.btnLatest.FlatAppearance.BorderSize = 0;
            this.btnLatest.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLatest.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnLatest.Location = new System.Drawing.Point(506, 18);
            this.btnLatest.Name = "btnLatest";
            this.btnLatest.Size = new System.Drawing.Size(112, 38);
            this.btnLatest.TabIndex = 2;
            this.btnLatest.Text = "Latest 🕒";
            this.btnLatest.Click += new System.EventHandler(this.btnLatest_Click);
            // 
            // btnSearch
            // 
            this.btnSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.btnSearch.FlatAppearance.BorderSize = 0;
            this.btnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearch.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSearch.ForeColor = System.Drawing.Color.White;
            this.btnSearch.Location = new System.Drawing.Point(371, 18);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(90, 38);
            this.btnSearch.TabIndex = 3;
            this.btnSearch.Text = "Search";
            this.btnSearch.UseVisualStyleBackColor = false;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // txtSearch
            // 
            this.txtSearch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSearch.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtSearch.Location = new System.Drawing.Point(22, 19);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(337, 37);
            this.txtSearch.TabIndex = 4;
            // 
            // pnlCreatePost
            // 
            this.pnlCreatePost.BackColor = System.Drawing.Color.WhiteSmoke;
            this.pnlCreatePost.Controls.Add(this.btnPost);
            this.pnlCreatePost.Controls.Add(this.txtContent);
            this.pnlCreatePost.Controls.Add(this.lblPostTitle);
            this.pnlCreatePost.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlCreatePost.Location = new System.Drawing.Point(248, 75);
            this.pnlCreatePost.Name = "pnlCreatePost";
            this.pnlCreatePost.Size = new System.Drawing.Size(1102, 175);
            this.pnlCreatePost.TabIndex = 2;
            this.pnlCreatePost.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlCreatePost_Paint);
            // 
            // btnPost
            // 
            this.btnPost.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(204)))), ((int)(((byte)(113)))));
            this.btnPost.FlatAppearance.BorderSize = 0;
            this.btnPost.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPost.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnPost.ForeColor = System.Drawing.Color.White;
            this.btnPost.Location = new System.Drawing.Point(720, 100);
            this.btnPost.Name = "btnPost";
            this.btnPost.Size = new System.Drawing.Size(112, 50);
            this.btnPost.TabIndex = 0;
            this.btnPost.Text = "Post";
            this.btnPost.UseVisualStyleBackColor = false;
            this.btnPost.Click += new System.EventHandler(this.btnPost_Click);
            // 
            // txtContent
            // 
            this.txtContent.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtContent.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtContent.Location = new System.Drawing.Point(27, 50);
            this.txtContent.Multiline = true;
            this.txtContent.Name = "txtContent";
            this.txtContent.Size = new System.Drawing.Size(675, 100);
            this.txtContent.TabIndex = 1;
            // 
            // lblPostTitle
            // 
            this.lblPostTitle.AutoSize = true;
            this.lblPostTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblPostTitle.Location = new System.Drawing.Point(22, 12);
            this.lblPostTitle.Name = "lblPostTitle";
            this.lblPostTitle.Size = new System.Drawing.Size(231, 32);
            this.lblPostTitle.TabIndex = 2;
            this.lblPostTitle.Text = "What\'s happening?";
            // 
            // flowFeed
            // 
            this.flowFeed.AutoScroll = true;
            this.flowFeed.BackColor = System.Drawing.Color.White;
            this.flowFeed.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowFeed.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowFeed.Location = new System.Drawing.Point(248, 250);
            this.flowFeed.Name = "flowFeed";
            this.flowFeed.Padding = new System.Windows.Forms.Padding(22, 25, 22, 25);
            this.flowFeed.Size = new System.Drawing.Size(1102, 625);
            this.flowFeed.TabIndex = 3;
            this.flowFeed.WrapContents = false;
            this.flowFeed.Paint += new System.Windows.Forms.PaintEventHandler(this.flowFeed_Paint);
            // 
            // Dashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1350, 875);
            this.Controls.Add(this.flowFeed);
            this.Controls.Add(this.pnlCreatePost);
            this.Controls.Add(this.pnlTopBar);
            this.Controls.Add(this.pnlSidebar);
            this.Name = "Dashboard";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Social Media Dashboard";
            this.pnlSidebar.ResumeLayout(false);
            this.pnlSidebar.PerformLayout();
            this.pnlTopBar.ResumeLayout(false);
            this.pnlTopBar.PerformLayout();
            this.pnlCreatePost.ResumeLayout(false);
            this.pnlCreatePost.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Panel pnlTopBar;
        private System.Windows.Forms.Panel pnlCreatePost;
        private System.Windows.Forms.FlowLayoutPanel flowFeed;
        private System.Windows.Forms.Label lblLogo;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Button btnShowFriends;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.Button btnProfile;
        private System.Windows.Forms.Button btnRequests;
        private System.Windows.Forms.Button btnAddFriend; // <--- Added Button Field
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnLatest;
        private System.Windows.Forms.Button btnTrending;
        private System.Windows.Forms.Button btnUndo;
        private System.Windows.Forms.Label lblPostTitle;
        private System.Windows.Forms.TextBox txtContent;
        private System.Windows.Forms.Button btnPost;
    }
}