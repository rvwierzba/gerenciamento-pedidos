using GerenciamentoPedidos.Web.Models;
using GerenciamentoPedidos.Web.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace GerenciamentoPedidos.Web.Controllers
{
    public class ProductController : Controller
    {
         private readonly ICustomerRepository _customerRepository;

        public ProductController(ICustomerRepository customerRepository)
        {
            _customerRepository = customerRepository;
        }
        
        public async Task<IActionResult> Index(string search)
        {
            IEnumerable<Customer> customers;
            if (!string.IsNullOrEmpty(search))
                customers = await _customerRepository.SearchAsync(search);
            else
                customers = await _customerRepository.GetAllAsync();

            ViewData["CurrentSearch"] = search;
            return View(customers);
        }

       
        public IActionResult Create() => View();

       
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Name,Email,Phone")] Customer customer)
        {
            if (ModelState.IsValid)
            {
                await _customerRepository.AddAsync(customer);
                TempData["SuccessMessage"] = "Cliente cadastrado com sucesso!";
                return RedirectToAction(nameof(Index));
            }
            return View(customer);
        }

        
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            
            var customer = await _customerRepository.GetByIdAsync(id.Value);
            if (customer == null) return NotFound();
            
            return View(customer);
        }

        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Email,Phone,RegistrationDate")] Customer customer)
        {
            if (id != customer.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    await _customerRepository.UpdateAsync(customer);
                    TempData["SuccessMessage"] = "Cliente atualizado com sucesso!";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", $"Erro ao atualizar: {ex.Message}");
                }
            }
            return View(customer);
        }

        
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            
            var customer = await _customerRepository.GetByIdAsync(id.Value);
            if (customer == null) return NotFound();
            
            return View(customer);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _customerRepository.DeleteAsync(id);
            TempData["SuccessMessage"] = "Cliente excluído com sucesso!";
            return RedirectToAction(nameof(Index));
        }
    }
}
