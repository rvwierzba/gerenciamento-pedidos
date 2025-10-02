using Dapper;
using GerenciamentoPedidos.Web.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace GerenciamentoPedidos.Web.Repositories
{
    public class ProductRepository: IProductRepository
    {
        private readonly string _connectionString;
        private IDbConnection GetConnection() => new SqlConnection(_connectionString);

        public ProductRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public async Task<IEnumerable<Product>> GetAllAsync()
        {
            using var connection = GetConnection();
            var sql = "SELECT * FROM Products ORDER BY Name";
            return await connection.QueryAsync<Product>(sql);
        }

        public async Task<Product> GetByIdAsync(int id)
        {
            using var connection = GetConnection();
            var sql = "SELECT * FROM Products WHERE Id = @Id";
            return await connection.QueryFirstOrDefaultAsync<Product>(sql, new { Id = id });
        }

        public async Task AddAsync(Product product)
        {
            using var connection = GetConnection();
            var sql = "INSERT INTO Products (Name, Description, Price, StockQuantity) VALUES (@Name, @Description, @Price, @StockQuantity)";
            await connection.ExecuteAsync(sql, product);
        }

        public async Task UpdateAsync(Product product)
        {
            using var connection = GetConnection();
            var sql = "UPDATE Products SET Name = @Name, Description = @Description, Price = @Price, StockQuantity = @StockQuantity WHERE Id = @Id";
            await connection.ExecuteAsync(sql, product);
        }

        public async Task DeleteAsync(int id)
        {
            using var connection = GetConnection();
            var sql = "DELETE FROM Products WHERE Id = @Id";
            await connection.ExecuteAsync(sql, new { Id = id });
        }

        public async Task<IEnumerable<Product>> SearchAsync(string term)
        {
            using var connection = GetConnection();
            var sql = "SELECT * FROM Products WHERE Name LIKE @SearchTerm";
            var searchTerm = $"%{term}%";
            return await connection.QueryAsync<Product>(sql, new { SearchTerm = searchTerm });
        }
        
       
        public async Task UpdateStockAsync(int productId, int quantityChange)
        {
            using var connection = GetConnection();
            var sql = "UPDATE Products SET StockQuantity = StockQuantity + @QuantityChange WHERE Id = @ProductId";
            await connection.ExecuteAsync(sql, new { ProductId = productId, QuantityChange = quantityChange });
        }
    }
}