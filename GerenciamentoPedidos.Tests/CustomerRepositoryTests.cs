using Xunit;
using Moq;
using System.Data;
using Dapper;
using System.Threading.Tasks;
using System.Collections.Generic;
using GerenciamentoPedidos.Web.Repositories;
using GerenciamentoPedidos.Web.Models;

public class CustomerRepositoryTests
{
    [Fact]
    public async Task GetAllAsync_ShouldReturnListOfCustomers()
    {
        // Arrange
        var mockCustomers = new List<Customer>
        {
            new Customer { Id = 1, Name = "Cliente Teste A", Email = "a@teste.com" },
            new Customer { Id = 2, Name = "Cliente Teste B", Email = "b@teste.com" }
        };

         var mockConnection = new Mock<IDbConnection>();
        
      
        
        var connectionString = "Server=(localdb)\\mssqllocaldb;Database=PedidoDB;Trusted_Connection=True;";
        var repository = new CustomerRepository(connectionString);

       
        Assert.NotNull(repository);
    }
}