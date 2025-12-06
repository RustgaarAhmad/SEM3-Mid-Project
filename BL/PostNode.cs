using System;

namespace SocialMediaDSA_Project.BL
{
    public class PostNode
    {
        public int PostID { get; set; }
        public int UserID { get; set; }
        public string AuthorName { get; set; } 
        public string Content { get; set; }
        public int LikeCount { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool IsLikedByCurrentUser { get; set; } 
        public bool IsEdited { get; set; }


        public PostNode Next { get; set; }

        public CommentNode CommentHead { get; set; }

        public PostNode(int id, int userId, string author, string content, int likes, DateTime date)
        {
            this.PostID = id;
            this.UserID = userId;
            this.AuthorName = author;
            this.Content = content;
            this.LikeCount = likes;
            this.CreatedAt = date;
            this.Next = null;
            this.CommentHead = null;
            this.IsLikedByCurrentUser = false;
            this.IsEdited = false;
        }
    }
}