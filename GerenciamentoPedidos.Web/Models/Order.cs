using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.ModelBinding.Binders;

namespace GerenciamentoPedidos.Web.Models
{
    public class Order
    {
       public int Id { get; set; }
        public int CustomerId { get; set; }
        public DateTime OrderDate { get; set; } = DateTime.Now; 
        public decimal TotalValue { get; set; }
        public string Status { get; set; } = "Novo";
                      
        public List<OrderItem> Items { get; set; } = new List<OrderItem>(); 
                
        public string CustomerName { get; set; } 
    }
}