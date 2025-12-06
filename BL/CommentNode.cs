using System;

namespace SocialMediaDSA_Project.BL
{
    public class CommentNode
    {
        public int CommentID { get; set; }
        public int UserID { get; set; }
        public string AuthorName { get; set; }
        public string Content { get; set; }
        public DateTime CreatedAt { get; set; }

        // Pointer to the next comment
        public CommentNode Next { get; set; }

        public CommentNode(int id, int userId, string author, string content, DateTime date)
        {
            this.CommentID = id;
            this.UserID = userId;
            this.AuthorName = author;
            this.Content = content;
            this.CreatedAt = date;
            this.Next = null;
        }
    }
}