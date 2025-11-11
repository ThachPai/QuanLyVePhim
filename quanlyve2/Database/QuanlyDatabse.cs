using System;
using System.Data.SQLite;
using System.IO;

namespace quanlyve2
{
    public static class QuanlyDatabase
    {
        // tao đường dẫn
        private static string dbFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Database");
        private static string dbFile = Path.Combine(dbFolder, "users.db");

        // Connection string
        private static string connectionString = $"Data Source={Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Database", "users.db")};Version=3;";

        public static void InitializeDatabase()
        {
            // Kiểm tra thư mục có tồn tại ko
            if (!Directory.Exists(dbFolder))
                Directory.CreateDirectory(dbFolder);

            // Không có tồn tại thì tạo
            if (!File.Exists(dbFile))
            {
                SQLiteConnection.CreateFile(dbFile);
                using (var connection = new SQLiteConnection(connectionString))
                {
                    connection.Open();
                    string sql = @"CREATE TABLE IF NOT EXISTS users (
                                    id INTEGER PRIMARY KEY AUTOINCREMENT,
                                    fullname TEXT NOT NULL,
                                    email TEXT NOT NULL,
                                    username TEXT UNIQUE NOT NULL,
                                    password TEXT NOT NULL
                                  );";
                    using (var command = new SQLiteCommand(sql, connection))
                    {
                        command.ExecuteNonQuery();
                    }
                }
            }
        }
        // hàm tạo user và thông tin của user 
        public static void AddUser(string fullname, string email, string username, string password)
        {
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                string sql = "INSERT INTO users (fullname, email, username, password) VALUES (@fullname, @email, @username, @password)";
                using (var command = new SQLiteCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@fullname", fullname); // họ tên
                    command.Parameters.AddWithValue("@email", email); //mail
                    command.Parameters.AddWithValue("@username", username); //tên đăng nhập
                    command.Parameters.AddWithValue("@password", password); //mật khẩu
                    command.ExecuteNonQuery();
                }
            }
        }

        public static bool CheckLogin(string username, string password)
        {
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                string sql = "SELECT COUNT(*) FROM users WHERE username=@username AND password=@password";
                using (var command = new SQLiteCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@username", username);
                    command.Parameters.AddWithValue("@password", password);
                    long count = (long)command.ExecuteScalar();
                    return count > 0;
                }
            }
        }
    }
}
