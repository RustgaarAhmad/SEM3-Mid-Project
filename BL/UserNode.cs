using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SocialMediaDSA_Project.BL
{
    public class UserNode
    {
        public int UserID { get; set; }
        public string Username { get; set; }
        public string FullName { get; set; }
        public string Bio { get; set; }

        // Pointer for the Linked List (Next Friend)
        public UserNode Next { get; set; }

        public UserNode(int id, string username, string fullname, string bio)
        {
            this.UserID = id;
            this.Username = username;
            this.FullName = fullname;
            this.Bio = bio;
            this.Next = null;
        }
    }
}