using Microsoft.AspNetCore.Mvc;
using AspNetEcommerceApp.Models;

namespace AspNetEcommerceApp.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            var products = new List<Product>
            {
                new Product { Id = 1, Name = "Laptop", Price = 55000, Description = "Gaming Laptop" },
                new Product { Id = 2, Name = "Smartphone", Price = 25000, Description = "Android Phone" },
                new Product { Id = 3, Name = "Headphones", Price = 3000, Description = "Wireless Headphones" }
            };

            return View(products);
        }
    }
}