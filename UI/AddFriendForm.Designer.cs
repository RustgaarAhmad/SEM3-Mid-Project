namespace SocialMediaDSA_Project.UI
{
    partial class AddFriendForm
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing) { if (disposing && (components != null)) components.Dispose(); base.Dispose(disposing); }

        private void InitializeComponent()
        {
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.btnSearch = new System.Windows.Forms.Button();
            this.pnlResult = new System.Windows.Forms.Panel();
            this.btnAdd = new System.Windows.Forms.Button();
            this.lblResultName = new System.Windows.Forms.Label();
            this.pnlResult.SuspendLayout();
            this.SuspendLayout();
            // 
            // txtSearch
            // 
            this.txtSearch.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.txtSearch.Location = new System.Drawing.Point(45, 77);
            this.txtSearch.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(328, 39);
            this.txtSearch.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.label1.Location = new System.Drawing.Point(39, 38);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(162, 28);
            this.label1.TabIndex = 1;
            this.label1.Text = "Search Username";
            // 
            // btnSearch
            // 
            this.btnSearch.BackColor = System.Drawing.Color.DodgerBlue;
            this.btnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearch.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnSearch.ForeColor = System.Drawing.Color.White;
            this.btnSearch.Location = new System.Drawing.Point(390, 74);
            this.btnSearch.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(120, 49);
            this.btnSearch.TabIndex = 2;
            this.btnSearch.Text = "Find";
            this.btnSearch.UseVisualStyleBackColor = false;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // pnlResult
            // 
            this.pnlResult.BackColor = System.Drawing.Color.WhiteSmoke;
            this.pnlResult.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlResult.Controls.Add(this.btnAdd);
            this.pnlResult.Controls.Add(this.lblResultName);
            this.pnlResult.Location = new System.Drawing.Point(45, 154);
            this.pnlResult.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.pnlResult.Name = "pnlResult";
            this.pnlResult.Size = new System.Drawing.Size(464, 107);
            this.pnlResult.TabIndex = 3;
            this.pnlResult.Visible = false;
            // 
            // btnAdd
            // 
            this.btnAdd.BackColor = System.Drawing.Color.SeaGreen;
            this.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdd.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnAdd.ForeColor = System.Drawing.Color.White;
            this.btnAdd.Location = new System.Drawing.Point(325, 31);
            this.btnAdd.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(120, 46);
            this.btnAdd.TabIndex = 1;
            this.btnAdd.Text = "Add +";
            this.btnAdd.UseVisualStyleBackColor = false;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // lblResultName
            // 
            this.lblResultName.AutoSize = true;
            this.lblResultName.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblResultName.Location = new System.Drawing.Point(22, 38);
            this.lblResultName.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblResultName.Name = "lblResultName";
            this.lblResultName.Size = new System.Drawing.Size(127, 30);
            this.lblResultName.TabIndex = 0;
            this.lblResultName.Text = "User Name";
            // 
            // AddFriendForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(570, 308);
            this.Controls.Add(this.pnlResult);
            this.Controls.Add(this.btnSearch);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtSearch);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "AddFriendForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Add New Friend";
            this.Load += new System.EventHandler(this.AddFriendForm_Load);
            this.pnlResult.ResumeLayout(false);
            this.pnlResult.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Panel pnlResult;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Label lblResultName;
    }
}


//namespace SocialMediaDSA_Project.UI
//{
//    partial class AddFriendForm
//    {
//        private System.ComponentModel.IContainer components = null;
//        protected override void Dispose(bool disposing) { if (disposing && (components != null)) components.Dispose(); base.Dispose(disposing); }

//        private void InitializeComponent()
//        {
//            this.label1 = new System.Windows.Forms.Label();
//            this.flowPeople = new System.Windows.Forms.FlowLayoutPanel();
//            this.SuspendLayout();
//            // 
//            // label1
//            // 
//            this.label1.AutoSize = true;
//            this.label1.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
//            this.label1.Location = new System.Drawing.Point(20, 15);
//            this.label1.Name = "label1";
//            this.label1.Size = new System.Drawing.Size(189, 25);
//            this.label1.TabIndex = 0;
//            this.label1.Text = "People You May Know";
//            // 
//            // flowPeople
//            // 
//            this.flowPeople.AutoScroll = true;
//            this.flowPeople.BackColor = System.Drawing.Color.WhiteSmoke;
//            this.flowPeople.Location = new System.Drawing.Point(20, 50);
//            this.flowPeople.Name = "flowPeople";
//            this.flowPeople.Size = new System.Drawing.Size(540, 380);
//            this.flowPeople.TabIndex = 1;
//            this.flowPeople.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
//            this.flowPeople.WrapContents = false;
//            // 
//            // AddFriendForm
//            // 
//            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
//            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
//            this.BackColor = System.Drawing.Color.White;
//            this.ClientSize = new System.Drawing.Size(584, 461);
//            this.Controls.Add(this.flowPeople);
//            this.Controls.Add(this.label1);
//            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
//            this.Name = "AddFriendForm";
//            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
//            this.Text = "Find Friends";
//            this.ResumeLayout(false);
//            this.PerformLayout();
//        }
//        private System.Windows.Forms.Label label1;
//        private System.Windows.Forms.FlowLayoutPanel flowPeople;
//    }
//}