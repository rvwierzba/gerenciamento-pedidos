using Dapper;
using GerenciamentoPedidos.Web.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace GerenciamentoPedidos.Web.Repositories
{
    public class OrderRepository : IOrderRepository
    {
        private readonly string _connectionString;
        private IDbConnection GetConnection() => new SqlConnection(_connectionString);

        public OrderRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public async Task<int> AddAsync(Order order, List<OrderItem> items)
        {
            using var connection = GetConnection();
            connection.Open(); 
            using var transaction = connection.BeginTransaction(); 

            try
            {
                var orderSql = "INSERT INTO Orders (CustomerId, TotalValue, Status, OrderDate) OUTPUT INSERTED.Id VALUES (@CustomerId, @TotalValue, @Status, @OrderDate)";
                
                
                var orderId = await connection.ExecuteScalarAsync<int>(orderSql, order, transaction);
               
                var itemSql = "INSERT INTO OrderItems (OrderId, ProductId, Quantity, UnitPrice) VALUES (@OrderId, @ProductId, @Quantity, @UnitPrice)";
                var stockSql = "UPDATE Products SET StockQuantity = StockQuantity - @Quantity WHERE Id = @ProductId AND StockQuantity >= @Quantity";
                
                foreach (var item in items)
                {
                    item.OrderId = orderId;
                    
                    var rowsAffected = await connection.ExecuteAsync(stockSql, new { item.Quantity, item.ProductId }, transaction);
                    
                    if (rowsAffected == 0)
                    {
                        throw new InvalidOperationException($"Estoque insuficiente para o produto ID: {item.ProductId}.");
                    }

                    
                    await connection.ExecuteAsync(itemSql, item, transaction);
                }

                order.Id = orderId; 
                transaction.Commit(); 
                
                return orderId;
            }
            catch (Exception)
            {
                transaction.Rollback(); 
                throw; 
            }
        }
        
        public async Task<IEnumerable<Order>> GetAllWithCustomerAndFilterAsync(string searchCustomerName, string status)
        {
            using var connection = GetConnection();
            
            var sql = @"
                SELECT 
                    o.Id, o.OrderDate, o.TotalValue, o.Status, 
                    c.Name AS CustomerName 
                FROM Orders o
                JOIN Customers c ON o.CustomerId = c.Id
                WHERE 1 = 1"; 
            
            var parameters = new DynamicParameters();

            if (!string.IsNullOrEmpty(searchCustomerName))
            {
                sql += " AND c.Name LIKE @CustomerName";
                parameters.Add("CustomerName", $"%{searchCustomerName}%");
            }
            
            if (!string.IsNullOrEmpty(status) && status != "All")
            {
                sql += " AND o.Status = @Status";
                parameters.Add("Status", status);
            }

            sql += " ORDER BY o.OrderDate DESC";
            
            return await connection.QueryAsync<Order>(sql, parameters);
        }

        public async Task<Order> GetDetailsByIdAsync(int id)
        {
            using var connection = GetConnection();
            var sql = @"
                SELECT 
                    o.*, c.Name AS CustomerName,
                    oi.*, p.Name AS ProductName
                FROM Orders o
                JOIN Customers c ON o.CustomerId = c.Id
                LEFT JOIN OrderItems oi ON o.Id = oi.OrderId
                LEFT JOIN Products p ON oi.ProductId = p.Id
                WHERE o.Id = @Id";

            var orderDictionary = new Dictionary<int, Order>();

            await connection.QueryAsync<Order, OrderItem, Order>(
                sql,
                (order, orderItem) =>
                {
                    if (!orderDictionary.TryGetValue(order.Id, out var existingOrder))
                    {
                        existingOrder = order;
                        orderDictionary.Add(order.Id, existingOrder);
                    }

                    if (orderItem != null)
                    {
                        existingOrder.Items.Add(orderItem);
                    }
                    return existingOrder;
                },
                new { Id = id },
                splitOn: "Id"
            );

            return orderDictionary.Values.FirstOrDefault();
        }
        
        public async Task UpdateStatusAsync(int id, string status)
        {
            using var connection = GetConnection();
            var sql = "UPDATE Orders SET Status = @Status WHERE Id = @Id";
            await connection.ExecuteAsync(sql, new { Id = id, Status = status });
        }
    }
}