using DemoMVC.Data;
using DemoMVC.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace DemoMVC.Controllers
{
    public class ProductsController : Controller
    {
        private readonly AppDbContext appDbContext;
        public ProductsController(AppDbContext appDbContext)
        {
            this.appDbContext = appDbContext;
        }

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("Username")))
            {
                context.Result = RedirectToAction("Login", "Account");
            }
            base.OnActionExecuting(context);
        }


        [HttpGet]
        public async Task<IActionResult> Index()
        {
           var products =  await appDbContext.Products.ToListAsync();
           ViewBag.Categories = await appDbContext.Categories.ToListAsync();
            return View(products);
        }

        [HttpGet]
        public async Task<IActionResult> Add()
        {
            ViewBag.Categories = await appDbContext.Categories.ToListAsync();
            return View();
        }
        [HttpPost]           
        public async Task<IActionResult> Add(AddProductViewModel addProductViewModel)
        {
            var product = new Product
            {
                Name = addProductViewModel.Name,
                Price = addProductViewModel.Price,
                Stock = addProductViewModel.Stock,
                CategoryId = addProductViewModel.CategoryId
            };
            if (ModelState.IsValid)
            {
                ViewBag.Categories = await appDbContext.Categories.ToListAsync();
                await appDbContext.Products.AddAsync(product);
                await appDbContext.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            return View();
        }
        [HttpGet]
        public async Task<IActionResult> Edit(int Id)
        {
            var product = await appDbContext.Products.FindAsync(Id);
            ViewBag.Categories = await appDbContext.Categories.ToListAsync();
            return View(product);
        }

        [HttpPost]
        public async Task<IActionResult> Edit (Product product)
        {
           var prod =  await appDbContext.Products.FindAsync(product.Id);

            if(prod is not null)
            {
                prod.Name = product.Name;
                prod.Price = product.Price;
                prod.Stock = product.Stock;

                await appDbContext.SaveChangesAsync();
                return RedirectToAction("Index");
            }

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var product = await appDbContext.Products.FindAsync(id);
            if (product != null)
            {
                appDbContext.Products.Remove(product);
                await appDbContext.SaveChangesAsync();
            }
            return RedirectToAction("Index");
        }
    }
}
