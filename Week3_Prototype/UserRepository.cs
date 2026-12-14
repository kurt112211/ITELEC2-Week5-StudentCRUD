using Microsoft.Data.SqlClient;
using System.Data;

namespace Week3_Prototype
{
    public class UserRepository
    {
        private readonly string _connectionString;

        public UserRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public bool UsernameExists(string username)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(
                "SELECT COUNT(1) FROM Users WHERE Username = @Username;", conn);
            cmd.Parameters.Add("@Username", SqlDbType.NVarChar, 50).Value = username.Trim();

            conn.Open();
            return (int)cmd.ExecuteScalar() > 0;
        }

        public bool RegisterUser(string username, string password)
        {
            var (salt, hash) = PasswordHasher.HashPassword(password);

            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(
                "INSERT INTO Users (Username, Salt, Hash) VALUES (@Username, @Salt, @Hash);", conn);
            cmd.Parameters.Add("@Username", SqlDbType.NVarChar, 50).Value = username.Trim();
            cmd.Parameters.Add("@Salt", SqlDbType.VarBinary, 16).Value = salt;
            cmd.Parameters.Add("@Hash", SqlDbType.VarBinary, 32).Value = hash;

            conn.Open();
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool ValidateLogin(string username, string password)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(
                "SELECT Salt, Hash FROM Users WHERE Username = @Username;", conn);
            cmd.Parameters.Add("@Username", SqlDbType.NVarChar, 50).Value = username.Trim();

            conn.Open();
            using var reader = cmd.ExecuteReader();
            if (!reader.Read())
            {
                return false;
            }

            byte[] salt = (byte[])reader["Salt"];
            byte[] storedHash = (byte[])reader["Hash"];
            return PasswordHasher.VerifyPassword(password, salt, storedHash);
        }
    }
}
