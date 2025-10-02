using Dapper;
using GerenciamentoPedidos.Web.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace GerenciamentoPedidos.Web.Repositories
{
    public class CustomerRepository : ICustomerRepository
    {
        private readonly string _connectionString;

        private IDbConnection GetConnection() => new SqlConnection(_connectionString);

        public CustomerRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public async Task<IEnumerable<Customer>> GetAllAsync()
        {
            using var connection = GetConnection();
            var sql = "SELECT * FROM Customers ORDER BY Name";
            return await connection.QueryAsync<Customer>(sql);
        }

        public async Task<Customer> GetByIdAsync(int id)
        {
            using var connection = GetConnection();
            var sql = "SELECT * FROM Customers WHERE Id = @Id";
            return await connection.QueryFirstOrDefaultAsync<Customer>(sql, new { Id = id });
        }

        public async Task AddAsync(Customer customer)
        {
            using var connection = GetConnection();
            var sql = "INSERT INTO Customers (Name, Email, Phone, RegistrationDate) VALUES (@Name, @Email, @Phone, GETDATE())";
            await connection.ExecuteAsync(sql, customer);
        }

        
        public async Task UpdateAsync(Customer customer)
        {
            using var connection = GetConnection();
            var sql = "UPDATE Customers SET Name = @Name, Email = @Email, Phone = @Phone WHERE Id = @Id";
            await connection.ExecuteAsync(sql, customer);
        }

        
        public async Task DeleteAsync(int id)
        {
            using var connection = GetConnection();
            var sql = "DELETE FROM Customers WHERE Id = @Id";
            await connection.ExecuteAsync(sql, new { Id = id });
        }
        
        public async Task<IEnumerable<Customer>> SearchAsync(string term)
        {
            using var connection = GetConnection();
            var sql = "SELECT * FROM Customers WHERE Name LIKE @SearchTerm OR Email LIKE @SearchTerm";
            var searchTerm = $"%{term}%";
            return await connection.QueryAsync<Customer>(sql, new { SearchTerm = searchTerm });
        }
    }
}