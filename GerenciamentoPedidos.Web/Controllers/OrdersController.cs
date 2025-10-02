using GerenciamentoPedidos.Web.Models;
using GerenciamentoPedidos.Web.Repositories;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using Microsoft.Extensions.Logging; 

namespace GerenciamentoPedidos.Web.Controllers
{
    public class OrdersController : Controller
    {
        private readonly IOrderRepository _orderRepository;
        private readonly ICustomerRepository _customerRepository;
        private readonly IProductRepository _productRepository;
        private readonly ILogger<OrdersController> _logger; 

        public OrdersController(
            IOrderRepository orderRepository, 
            ICustomerRepository customerRepository, 
            IProductRepository productRepository,
            ILogger<OrdersController> logger) 
        {
            _orderRepository = orderRepository;
            _customerRepository = customerRepository;
            _productRepository = productRepository;
            _logger = logger; 
        }

        
        public async Task<IActionResult> Index(string searchCustomerName, string status)
        {
            var orders = await _orderRepository.GetAllWithCustomerAndFilterAsync(searchCustomerName, status);
            
            ViewBag.CurrentCustomerSearch = searchCustomerName;
            ViewBag.CurrentStatus = status;
            ViewBag.Statuses = new List<string> { "All", "Novo", "Processando", "Finalizado", "Cancelado" }; 
            
            return View(orders);
        }

        
        public async Task<IActionResult> Create()
        {
            ViewBag.Customers = await _customerRepository.GetAllAsync();
            ViewBag.Products = await _productRepository.GetAllAsync();
            
            return View(new Order()); 
        }

       
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Order order, [FromForm] string itemsJson)
        {
            List<OrderItem> items = new List<OrderItem>();
            
            try
            {
                items = JsonSerializer.Deserialize<List<OrderItem>>(itemsJson) ?? new List<OrderItem>();
            }
            catch
            {
                ModelState.AddModelError("", "Invalid format for order items data.");
            }
            
            if (!items.Any())
            {
                ModelState.AddModelError("", "The order must contain at least one item.");
            }
            
            if (ModelState.IsValid && items.Any())
            {
                try
                {
                    int newOrderId = await _orderRepository.AddAsync(order, items);
                    
                    TempData["SuccessMessage"] = $"Order {newOrderId} registered and stock deducted successfully!";
                    return RedirectToAction(nameof(Details), new { id = newOrderId });
                }
                catch (InvalidOperationException ex)
                {
                    ModelState.AddModelError("", ex.Message);
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", $"A critical error occurred while saving the order: {ex.Message}");
                }
            }

            ViewBag.Customers = await _customerRepository.GetAllAsync();
            ViewBag.Products = await _productRepository.GetAllAsync();
            
            return View(order); 
        }

        
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            
            var order = await _orderRepository.GetDetailsByIdAsync(id.Value);
            
            if (order == null) return NotFound();
            
            ViewBag.Statuses = new List<string> { "Novo", "Processando", "Finalizado", "Cancelado" };
            
            return View(order);
        }
        
        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(int orderId, string newStatus)
        {
            if (string.IsNullOrEmpty(newStatus))
            {
                TempData["Error"] = "Status cannot be empty.";
                return RedirectToAction(nameof(Details), new { id = orderId });
            }

            try
            {
                await _orderRepository.UpdateStatusAsync(orderId, newStatus);
                                
                _logger.LogWarning($"[NOTIFICATION] Order {orderId} status changed to: {newStatus}.");
                
                TempData["SuccessMessage"] = $"Order status updated to '{newStatus}'.";
                return RedirectToAction(nameof(Details), new { id = orderId });
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error updating status: {ex.Message}";
                return RedirectToAction(nameof(Details), new { id = orderId });
            }
        }
    }
}