using GerenciamentoPedidos.Web.Models;

namespace GerenciamentoPedidos.Web.Repositories
{
    public interface IOrderRepository
    {
        Task<int> AddAsync(Order order, List<OrderItem> items); 

        Task<IEnumerable<Order>> GetAllWithCustomerAndFilterAsync(string searchCustomerName, string status);
        
        Task<Order> GetDetailsByIdAsync(int id); 
        
        Task UpdateStatusAsync(int id, string status);
    }
}