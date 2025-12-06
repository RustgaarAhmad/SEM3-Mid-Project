using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SocialMediaDSA_Project
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            SocialMediaDSA_Project.DL.DatabaseHelper db = new SocialMediaDSA_Project.DL.DatabaseHelper();

            if (db.TestConnection())
            {
                MessageBox.Show("Connection Successful! You are ready for Step 2.");
            }
            else
            {
                MessageBox.Show("Connection Failed. Check your password or database name.");
            }
        }
    }
}
