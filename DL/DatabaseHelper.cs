using System;
using System.Data;
using MySql.Data.MySqlClient; 

namespace SocialMediaDSA_Project.DL
{
    public class DatabaseHelper
    {
        private string connectionString = "Server=localhost;Database=socialmediafeeddb;Uid=root;Pwd=1234567890-=;";
        public MySqlConnection GetConnection()
        {
            return new MySqlConnection(connectionString);
        }

        public bool TestConnection()
        {
            using (MySqlConnection conn = GetConnection())
            {
                try
                {
                    conn.Open();
                    return true; 
                }
                catch (Exception ex)
                {
                    return false; 
                }
            }
        }
    }
}