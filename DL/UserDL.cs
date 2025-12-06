using System;
using MySql.Data.MySqlClient;
using SocialMediaDSA_Project.BL;

namespace SocialMediaDSA_Project.DL
{
    public class UserDL
    {
        private DatabaseHelper db = new DatabaseHelper();

        // 1. LOGIN
        public UserNode Login(string username, string password)
        {
            using (MySqlConnection conn = db.GetConnection())
            {
                conn.Open();
                string query = "SELECT * FROM Users WHERE Username=@u AND Password=@p";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@u", username);
                cmd.Parameters.AddWithValue("@p", password);

                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new UserNode(
                            Convert.ToInt32(reader["UserID"]),
                            reader["Username"].ToString(),
                            reader["FullName"].ToString(),
                            reader["Bio"].ToString()
                        );
                    }
                }
            }
            return null;
        }

        // 2. LOAD FRIENDS (Linked List)
        public UserLinkedList LoadFriends(int currentUserId)
        {
            UserLinkedList list = new UserLinkedList();
            using (MySqlConnection conn = db.GetConnection())
            {
                conn.Open();
                string query = @"
                    SELECT u.UserID, u.Username, u.FullName, u.Bio
                    FROM Users u
                    JOIN Friendships f ON (u.UserID = f.ReceiverID OR u.UserID = f.SenderID)
                    WHERE (f.SenderID = @id OR f.ReceiverID = @id) 
                    AND f.Status = 'Accepted'
                    AND u.UserID != @id";

                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", currentUserId);

                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.AddFriend(new UserNode(
                            Convert.ToInt32(reader["UserID"]),
                            reader["Username"].ToString(),
                            reader["FullName"].ToString(),
                            reader["Bio"].ToString()
                        ));
                    }
                }
            }
            return list;
        }

        // 3. REGISTER USER
        public bool RegisterUser(string username, string password, string fullname, string bio)
        {
            using (MySqlConnection conn = db.GetConnection())
            {
                try
                {
                    conn.Open();
                    string query = "INSERT INTO Users (Username, Password, FullName, Bio, JoinDate) VALUES (@u, @p, @fn, @b, NOW())";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@u", username);
                    cmd.Parameters.AddWithValue("@p", password);
                    cmd.Parameters.AddWithValue("@fn", fullname);
                    cmd.Parameters.AddWithValue("@b", bio);
                    return cmd.ExecuteNonQuery() > 0;
                }
                catch (Exception ex)
                {
                    System.Windows.Forms.MessageBox.Show("Registration Error: " + ex.Message);
                    return false;
                }
            }
        }

        // 4. DELETE USER
        public bool DeleteUser(int userId, string password)
        {
            using (MySqlConnection conn = db.GetConnection())
            {
                try
                {
                    conn.Open();
                    string checkQuery = "SELECT COUNT(*) FROM Users WHERE UserID = @id AND Password = @p";
                    MySqlCommand checkCmd = new MySqlCommand(checkQuery, conn);
                    checkCmd.Parameters.AddWithValue("@id", userId);
                    checkCmd.Parameters.AddWithValue("@p", password);

                    if (Convert.ToInt32(checkCmd.ExecuteScalar()) == 0) return false;

                    string deleteQuery = "DELETE FROM Users WHERE UserID = @id";
                    MySqlCommand deleteCmd = new MySqlCommand(deleteQuery, conn);
                    deleteCmd.Parameters.AddWithValue("@id", userId);
                    deleteCmd.ExecuteNonQuery();
                    return true;
                }
                catch { return false; }
            }
        }

        // 5. GET PENDING REQUESTS
        public UserLinkedList GetPendingRequests(int currentUserId)
        {
            UserLinkedList list = new UserLinkedList();
            using (MySqlConnection conn = db.GetConnection())
            {
                conn.Open();
                string query = @"
                    SELECT u.UserID, u.Username, u.FullName, u.Bio
                    FROM Users u
                    JOIN Friendships f ON u.UserID = f.SenderID
                    WHERE f.ReceiverID = @id AND f.Status = 'Pending'";

                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", currentUserId);

                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.AddFriend(new UserNode(
                            Convert.ToInt32(reader["UserID"]),
                            reader["Username"].ToString(),
                            reader["FullName"].ToString(),
                            reader["Bio"].ToString()
                        ));
                    }
                }
            }
            return list;
        }

        // 6. RESPOND TO REQUEST
        public void RespondToRequest(int senderId, int receiverId, bool accept)
        {
            using (MySqlConnection conn = db.GetConnection())
            {
                try
                {
                    conn.Open();
                    if (accept)
                    {
                        string query = "UPDATE Friendships SET Status = 'Accepted' WHERE SenderID = @sid AND ReceiverID = @rid";
                        MySqlCommand cmd = new MySqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@sid", senderId);
                        cmd.Parameters.AddWithValue("@rid", receiverId);
                        cmd.ExecuteNonQuery();
                    }
                    else
                    {
                        string query = "DELETE FROM Friendships WHERE SenderID = @sid AND ReceiverID = @rid";
                        MySqlCommand cmd = new MySqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@sid", senderId);
                        cmd.Parameters.AddWithValue("@rid", receiverId);
                        cmd.ExecuteNonQuery();
                    }
                }
                catch { }
            }
        }

        // 7. UPDATE USER
        public bool UpdateUser(int userId, string fullName, string bio, string password)
        {
            using (MySqlConnection conn = db.GetConnection())
            {
                try
                {
                    conn.Open();
                    string query;
                    if (string.IsNullOrEmpty(password))
                        query = "UPDATE Users SET FullName = @fn, Bio = @b WHERE UserID = @id";
                    else
                        query = "UPDATE Users SET FullName = @fn, Bio = @b, Password = @p WHERE UserID = @id";

                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@fn", fullName);
                    cmd.Parameters.AddWithValue("@b", bio);
                    cmd.Parameters.AddWithValue("@id", userId);
                    if (!string.IsNullOrEmpty(password)) cmd.Parameters.AddWithValue("@p", password);

                    return cmd.ExecuteNonQuery() > 0;
                }
                catch { return false; }
            }
        }

        // 8. FIND USER BY USERNAME (For sending requests)
        public UserNode FindUserByUsername(string username)
        {
            using (MySqlConnection conn = db.GetConnection())
            {
                conn.Open();
                string query = "SELECT * FROM Users WHERE Username = @u";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@u", username);

                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new UserNode(
                            Convert.ToInt32(reader["UserID"]),
                            reader["Username"].ToString(),
                            reader["FullName"].ToString(),
                            reader["Bio"].ToString()
                        );
                    }
                }
            }
            return null;
        }

        // 9. CHECK IF ALREADY CONNECTED
        public bool IsFriendOrRequested(int myId, int targetId)
        {
            using (MySqlConnection conn = db.GetConnection())
            {
                conn.Open();
                string query = "SELECT COUNT(*) FROM Friendships WHERE (SenderID=@a AND ReceiverID=@b) OR (SenderID=@b AND ReceiverID=@a)";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@a", myId);
                cmd.Parameters.AddWithValue("@b", targetId);
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        // 10. SEND FRIEND REQUEST
        public bool SendFriendRequest(int myId, int targetId)
        {
            using (MySqlConnection conn = db.GetConnection())
            {
                try
                {
                    conn.Open();
                    string query = "INSERT INTO Friendships (SenderID, ReceiverID, Status) VALUES (@s, @r, 'Pending')";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@s", myId);
                    cmd.Parameters.AddWithValue("@r", targetId);
                    return cmd.ExecuteNonQuery() > 0;
                }
                catch { return false; }
            }
        }

        // 11. GET USER PROFILE
        public UserNode GetUserProfile(int userId)
        {
            using (MySqlConnection conn = db.GetConnection())
            {
                conn.Open();
                string query = "SELECT * FROM Users WHERE UserID = @id";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", userId);

                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new UserNode(
                            Convert.ToInt32(reader["UserID"]),
                            reader["Username"].ToString(),
                            reader["FullName"].ToString(),
                            reader["Bio"].ToString()
                        );
                    }
                }
            }
            return null;
        }

        // 11. GET STRANGERS (People who are not friends and not requested)
        //public UserLinkedList GetStrangers(int currentUserId)
        //{
        //    UserLinkedList list = new UserLinkedList();
        //    using (MySqlConnection conn = db.GetConnection())
        //    {
        //        conn.Open();
        //        // Complex Query: Select users who are NOT ME and NOT in my Friendships table (either sent or received)
        //        string query = @"
        //            SELECT * FROM Users 
        //            WHERE UserID != @me 
        //            AND UserID NOT IN (
        //                SELECT ReceiverID FROM Friendships WHERE SenderID = @me
        //                UNION
        //                SELECT SenderID FROM Friendships WHERE ReceiverID = @me
        //            )";

        //        MySqlCommand cmd = new MySqlCommand(query, conn);
        //        cmd.Parameters.AddWithValue("@me", currentUserId);

        //        using (MySqlDataReader reader = cmd.ExecuteReader())
        //        {
        //            while (reader.Read())
        //            {
        //                list.AddFriend(new UserNode(
        //                    Convert.ToInt32(reader["UserID"]),
        //                    reader["Username"].ToString(),
        //                    reader["FullName"].ToString(),
        //                    reader["Bio"].ToString()
        //                ));
        //            }
        //        }
        //    }
        //    return list;
        //}


    }
}