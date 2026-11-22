using Dapper;
using KhoyaPaya.Interfaces;
using KhoyaPaya.Models;
using Microsoft.Data.SqlClient;

namespace KhoyaPaya.Repositories
{
    public class ItemRepository : IItemRepository
    {
        private readonly string _connectionString;

        public ItemRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public List<ItemModel> GetAllItems()
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string sql = "SELECT Id, Title, Description, Category, ImagePath, PostedBy, CreatedAt FROM items ORDER BY CreatedAt DESC";
                return conn.Query<ItemModel>(sql).ToList();
            }
        }

        public List<ItemModel> SearchItems(string searchText, string category)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string sql = @"SELECT Id, Title, Description, Category, ImagePath, PostedBy, CreatedAt 
                               FROM items 
                               WHERE (@SearchText IS NULL OR Title LIKE '%' + @SearchText + '%' OR Description LIKE '%' + @SearchText + '%')
                                 AND (@Category IS NULL OR @Category = '' OR Category = @Category)
                               ORDER BY CreatedAt DESC";

                var parameters = new
                {
                    SearchText = string.IsNullOrWhiteSpace(searchText) ? null : searchText,
                    Category = string.IsNullOrWhiteSpace(category) ? null : category
                };

                return conn.Query<ItemModel>(sql, parameters).ToList();
            }
        }

        public void AddItem(ItemModel item)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string sql = @"INSERT INTO items (Title, Description, Category, ImagePath, PostedBy, CreatedAt) 
                               VALUES (@Title, @Description, @Category, @ImagePath, @PostedBy, @CreatedAt)";

                conn.Execute(sql, item);
            }
        }
    }
}