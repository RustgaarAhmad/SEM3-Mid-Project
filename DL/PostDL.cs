using System;
using MySql.Data.MySqlClient;
using SocialMediaDSA_Project.BL; 

namespace SocialMediaDSA_Project.DL
{
    public class PostDL
    {
        private DatabaseHelper db = new DatabaseHelper();

        // 1. LOAD FEED (QUEUE)
        //public FeedQueue LoadGlobalFeed()
        //{
        //    FeedQueue queue = new FeedQueue();

        //    using (MySqlConnection conn = db.GetConnection())
        //    {
        //        try
        //        {
        //            conn.Open();
        //            // Get posts + Author Name
        //            string query = @"
        //                SELECT p.PostID, p.UserID, u.Username, p.Content, p.LikeCount, p.CreatedAt 
        //                FROM Posts p
        //                JOIN Users u ON p.UserID = u.UserID
        //                WHERE p.IsDeleted = 0 
        //                ORDER BY p.CreatedAt DESC";

        //            MySqlCommand cmd = new MySqlCommand(query, conn);

        //            using (MySqlDataReader reader = cmd.ExecuteReader())
        //            {
        //                while (reader.Read())
        //                {
        //                    PostNode node = new PostNode(
        //                        Convert.ToInt32(reader["PostID"]),
        //                        Convert.ToInt32(reader["UserID"]),
        //                        reader["Username"].ToString(),
        //                        reader["Content"].ToString(),
        //                        Convert.ToInt32(reader["LikeCount"]),
        //                        Convert.ToDateTime(reader["CreatedAt"])
        //                    );

        //                    // Enqueue into our Custom Data Structure
        //                    queue.Enqueue(node);
        //                }
        //            }
        //        }
        //        catch (Exception ex) { Console.WriteLine(ex.Message); }
        //    }
        //    return queue;
        //}

        // UPDATED FOR MODULE 3: Now accepts a sortMode ("LATEST" or "TRENDING")
        public FeedQueue LoadGlobalFeed(string sortMode)
        {
            FeedQueue queue = new FeedQueue();

            using (MySqlConnection conn = db.GetConnection())
            {
                try
                {
                    conn.Open();

                    // 1. ALGORITHM LOGIC: Determine the SQL Sort Order
                    string orderBy = "CreatedAt DESC"; // Default: Newest first

                    if (sortMode == "TRENDING")
                    {
                        orderBy = "LikeCount DESC"; // Algorithm: Most likes first
                    }

                    // 2. Inject the sort order into the query
                    string query = $@"
                        SELECT p.PostID, p.UserID, u.Username, p.Content, p.LikeCount, p.CreatedAt 
                        FROM Posts p
                        JOIN Users u ON p.UserID = u.UserID
                        WHERE p.IsDeleted = 0 
                        ORDER BY p.{orderBy}";

                    MySqlCommand cmd = new MySqlCommand(query, conn);

                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            PostNode node = new PostNode(
                                Convert.ToInt32(reader["PostID"]),
                                Convert.ToInt32(reader["UserID"]),
                                reader["Username"].ToString(),
                                reader["Content"].ToString(),
                                Convert.ToInt32(reader["LikeCount"]),
                                Convert.ToDateTime(reader["CreatedAt"])
                            );
                            queue.Enqueue(node);
                        }
                    }
                }
                catch (Exception ex) { Console.WriteLine(ex.Message); }
            }
            return queue;
        }

        //public bool CreatePost(int userId, string content)
        //{
        //    using (MySqlConnection conn = db.GetConnection())
        //    {
        //        try
        //        {
        //            conn.Open();
        //            string query = "INSERT INTO Posts (UserID, Content, LikeCount, IsDeleted, CreatedAt) VALUES (@u, @c, 0, 0, NOW())";
        //            MySqlCommand cmd = new MySqlCommand(query, conn);
        //            cmd.Parameters.AddWithValue("@u", userId);
        //            cmd.Parameters.AddWithValue("@c", content);

        //            return cmd.ExecuteNonQuery() > 0;
        //        }
        //        catch { return false; }
        //    }
        //}


        public bool CreatePost(int userId, string content)
        {
            using (MySqlConnection conn = db.GetConnection())
            {
                try
                {
                    conn.Open();
                    // Ensure the column names match your database EXACTLY
                    string query = "INSERT INTO Posts (UserID, Content, LikeCount, IsDeleted, CreatedAt) VALUES (@u, @c, 0, 0, NOW())";

                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@u", userId);
                    cmd.Parameters.AddWithValue("@c", content);

                    return cmd.ExecuteNonQuery() > 0;
                }
                catch (Exception ex)
                {
                    // THIS IS THE IMPORTANT PART
                    System.Windows.Forms.MessageBox.Show("DATABASE ERROR: " + ex.Message);
                    return false;
                }
            }
        }

        // 3. DELETE POST (Soft Delete for Undo feature)
        public void DeletePost(int postId)
        {
            using (MySqlConnection conn = db.GetConnection())
            {
                try
                {
                    conn.Open();
                    // We don't actually delete data, we just hide it (IsDeleted = 1)
                    string query = "UPDATE Posts SET IsDeleted = 1 WHERE PostID = @id";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", postId);
                    cmd.ExecuteNonQuery();
                }
                catch { }
            }
        }

        // 4. LIKE POST (Simple increment for now)
        //public void LikePost(int postId)
        //{
        //    using (MySqlConnection conn = db.GetConnection())
        //    {
        //        try
        //        {
        //            conn.Open();
        //            string query = "UPDATE Posts SET LikeCount = LikeCount + 1 WHERE PostID = @id";
        //            MySqlCommand cmd = new MySqlCommand(query, conn);
        //            cmd.Parameters.AddWithValue("@id", postId);
        //            cmd.ExecuteNonQuery();
        //        }
        //        catch { }
        //    }
        //}


        // 4. LIKE POST (Updated to fill 'Likes' table)
        public void LikePost(int postId, int userId)
        {
            using (MySqlConnection conn = db.GetConnection())
            {
                try
                {
                    conn.Open();

                    // Step A: Insert into Likes Table
                    string insertQuery = "INSERT INTO Likes (UserID, PostID, LikedAt) VALUES (@u, @p, NOW())";
                    MySqlCommand cmd1 = new MySqlCommand(insertQuery, conn);
                    cmd1.Parameters.AddWithValue("@u", userId);
                    cmd1.Parameters.AddWithValue("@p", postId);
                    cmd1.ExecuteNonQuery();

                    // Step B: Update the Counter on the Post
                    string updateQuery = "UPDATE Posts SET LikeCount = LikeCount + 1 WHERE PostID = @p";
                    MySqlCommand cmd2 = new MySqlCommand(updateQuery, conn);
                    cmd2.Parameters.AddWithValue("@p", postId);
                    cmd2.ExecuteNonQuery();
                }
                catch
                {
                   
                }
            }
        }

        // 6. EDIT POST (Module 2 Requirement)
        public void EditPost(int postId, string newContent)
        {
            using (MySqlConnection conn = db.GetConnection())
            {
                try
                {
                    conn.Open();
                    // Update the content and mark it as edited
                    string query = "UPDATE Posts SET Content = @c, IsEdited = 1 WHERE PostID = @id";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@c", newContent);
                    cmd.Parameters.AddWithValue("@id", postId);
                    cmd.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    System.Windows.Forms.MessageBox.Show("Edit Error: " + ex.Message);
                }
            }
        }

        // 7. ADD COMMENT (Module 2 Requirement)
        public void AddComment(int postId, int userId, string content)
        {
            using (MySqlConnection conn = db.GetConnection())
            {
                try
                {
                    conn.Open();
                    string query = "INSERT INTO Comments (PostID, UserID, Content, CreatedAt) VALUES (@pid, @uid, @c, NOW())";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@pid", postId);
                    cmd.Parameters.AddWithValue("@uid", userId);
                    cmd.Parameters.AddWithValue("@c", content);
                    cmd.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    System.Windows.Forms.MessageBox.Show("Comment Error: " + ex.Message);
                }
            }
        }

        // UN-DELETE POST (For Module 4 Undo)
        public void UndoDelete(int postId)
        {
            using (MySqlConnection conn = db.GetConnection())
            {
                try
                {
                    conn.Open();
                    string query = "UPDATE Posts SET IsDeleted = 0 WHERE PostID = @id";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", postId);
                    cmd.ExecuteNonQuery();
                }
                catch { }
            }
        }

        // 9. UNLIKE POST (For Module 4: Undo Like)
        public void UnlikePost(int postId)
        {
            using (MySqlConnection conn = db.GetConnection())
            {
                try
                {
                    conn.Open();
                    // Decrease like count
                    string query = "UPDATE Posts SET LikeCount = LikeCount - 1 WHERE PostID = @id";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", postId);
                    cmd.ExecuteNonQuery();
                }
                catch { }
            }
        }

        // 8. SEARCH POSTS (Module 5 Requirement)
        //public FeedQueue SearchPosts(string keyword)
        //{
        //    FeedQueue queue = new FeedQueue();
        //    using (MySqlConnection conn = db.GetConnection())
        //    {
        //        try
        //        {
        //            conn.Open();
        //            string query = @"
        //                SELECT p.PostID, p.UserID, u.Username, p.Content, p.LikeCount, p.CreatedAt 
        //                FROM Posts p
        //                JOIN Users u ON p.UserID = u.UserID
        //                WHERE p.IsDeleted = 0 
        //                AND p.Content LIKE @k
        //                ORDER BY p.CreatedAt DESC";

        //            MySqlCommand cmd = new MySqlCommand(query, conn);
        //            cmd.Parameters.AddWithValue("@k", "%" + keyword + "%");

        //            using (MySqlDataReader reader = cmd.ExecuteReader())
        //            {
        //                while (reader.Read())
        //                {
        //                    PostNode node = new PostNode(
        //                        Convert.ToInt32(reader["PostID"]),
        //                        Convert.ToInt32(reader["UserID"]),
        //                        reader["Username"].ToString(),
        //                        reader["Content"].ToString(),
        //                        Convert.ToInt32(reader["LikeCount"]),
        //                        Convert.ToDateTime(reader["CreatedAt"])
        //                    );
        //                    queue.Enqueue(node);
        //                }
        //            }
        //        }
        //        catch { }
        //    }
        //    return queue;
        //}


        // 8. SEARCH POSTS (Updated with Logging)
        // 8. SEARCH POSTS (Fixed return statement)
        public FeedQueue SearchPosts(string keyword, int userId)
        {
            // PART A: LOG THE SEARCH (Save to History)
            using (MySqlConnection logConn = db.GetConnection())
            {
                try
                {
                    logConn.Open();
                    string logQuery = "INSERT INTO SearchLogs (UserID, SearchQuery, SearchedAt) VALUES (@u, @q, NOW())";
                    MySqlCommand logCmd = new MySqlCommand(logQuery, logConn);
                    logCmd.Parameters.AddWithValue("@u", userId);
                    logCmd.Parameters.AddWithValue("@q", keyword);
                    logCmd.ExecuteNonQuery();
                }
                catch { } // Ignore logging errors
            }

            // PART B: PERFORM THE SEARCH
            FeedQueue queue = new FeedQueue(); // <--- Create Queue here

            using (MySqlConnection conn = db.GetConnection())
            {
                try
                {
                    conn.Open();
                    string query = @"
                        SELECT p.PostID, p.UserID, u.Username, p.Content, p.LikeCount, p.CreatedAt 
                        FROM Posts p
                        JOIN Users u ON p.UserID = u.UserID
                        WHERE p.IsDeleted = 0 
                        AND p.Content LIKE @k
                        ORDER BY p.CreatedAt DESC";

                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@k", "%" + keyword + "%");

                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            PostNode node = new PostNode(
                                Convert.ToInt32(reader["PostID"]),
                                Convert.ToInt32(reader["UserID"]),
                                reader["Username"].ToString(),
                                reader["Content"].ToString(),
                                Convert.ToInt32(reader["LikeCount"]),
                                Convert.ToDateTime(reader["CreatedAt"])
                            );
                            queue.Enqueue(node);
                        }
                    }
                }
                catch { }
            }

            return queue; 
        }

        // 11. GET USER POSTS (For Profile Page)
        public FeedQueue GetUserPosts(int targetUserId)
        {
            FeedQueue queue = new FeedQueue();
            using (MySqlConnection conn = db.GetConnection())
            {
                try
                {
                    conn.Open();
                    string query = @"
                        SELECT p.PostID, p.UserID, u.Username, p.Content, p.LikeCount, p.CreatedAt 
                        FROM Posts p
                        JOIN Users u ON p.UserID = u.UserID
                        WHERE p.UserID = @id AND p.IsDeleted = 0 
                        ORDER BY p.CreatedAt DESC";

                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", targetUserId);

                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            PostNode node = new PostNode(
                                Convert.ToInt32(reader["PostID"]),
                                Convert.ToInt32(reader["UserID"]),
                                reader["Username"].ToString(),
                                reader["Content"].ToString(),
                                Convert.ToInt32(reader["LikeCount"]),
                                Convert.ToDateTime(reader["CreatedAt"])
                            );
                            queue.Enqueue(node);
                        }
                    }
                }
                catch { }
            }
            return queue;
        }

    }
}