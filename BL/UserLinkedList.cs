using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SocialMediaDSA_Project.BL
{
    public class UserLinkedList
    {
        public UserNode Head { get; private set; }

        public UserLinkedList()
        {
            Head = null;
        }

        public void AddFriend(UserNode newFriend)
        {
            if (Head == null)
            {
                Head = newFriend;
            }
            else
            {
                newFriend.Next = Head;
                Head = newFriend;
            }
        }

        public UserNode FindFriend(int userId)
        {
            UserNode current = Head;
            while (current != null)
            {
                if (current.UserID == userId)
                    return current;
                current = current.Next;
            }
            return null;
        }
    }
}