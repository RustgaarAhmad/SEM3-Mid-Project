using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SocialMediaDSA_Project.BL
{
    public class FeedQueue
    {
        public PostNode Front { get; private set; }
        public PostNode Rear { get; private set; }

        public FeedQueue()
        {
            Front = null;
            Rear = null;
        }

        // Add post to the back of the line
        public void Enqueue(PostNode newNode)
        {
            if (Front == null)
            {
                Front = newNode;
                Rear = newNode;
            }
            else
            {
                Rear.Next = newNode; 
                Rear = newNode;      
            }
        }

        public PostNode Dequeue()
        {
            if (Front == null) return null;

            PostNode temp = Front;
            Front = Front.Next;

            if (Front == null) Rear = null;

            return temp;
        }

        public bool IsEmpty()
        {
            return Front == null;
        }
    }
}