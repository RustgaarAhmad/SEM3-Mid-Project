using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SocialMediaDSA_Project.BL
{
    public class ActionNode
    {
        public string ActionType; 
        public int PostID;

        public ActionNode(string type, int id)
        {
            this.ActionType = type;
            this.PostID = id;
        }
    }
}
