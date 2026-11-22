using Dapper;
using KhoyaPaya.Interfaces;
using KhoyaPaya.Models;
using Microsoft.Data.SqlClient;

namespace KhoyaPaya.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly string _connectionString;

        public UserRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public List<ItemModel> GetItemsByUser(string email)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string sql = "SELECT Id, Title, Description, Category, ImagePath, PostedBy, CreatedAt FROM items WHERE PostedBy = @Email ORDER BY CreatedAt DESC";
                return conn.Query<ItemModel>(sql, new { Email = email }).ToList();
            }
        }

        public int GetTotalRegisteredUsers()
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string sql = "SELECT COUNT(*) FROM AspNetUsers";
                return conn.ExecuteScalar<int>(sql);
            }
        }
    }
}