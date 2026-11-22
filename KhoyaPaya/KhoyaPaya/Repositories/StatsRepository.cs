using Dapper;
using KhoyaPaya.Interfaces;
using Microsoft.Data.SqlClient;

namespace KhoyaPaya.Repositories
{
    public class StatsRepository : IStatsRepository
    {
        private readonly string _connectionString;

        public StatsRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public int GetLostItemsCount()
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string sql = "SELECT COUNT(*) FROM items WHERE Category = 'LOST'";
                return conn.ExecuteScalar<int>(sql);
            }
        }

        public int GetFoundItemsCount()
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string sql = "SELECT COUNT(*) FROM items WHERE Category = 'FOUND'";
                return conn.ExecuteScalar<int>(sql);
            }
        }
    }
}