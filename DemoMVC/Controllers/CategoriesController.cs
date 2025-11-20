using DemoMVC.Data;
using DemoMVC.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DemoMVC.Controllers
{

    public class CategoriesController : Controller
    {
        private AppDbContext appDbContext;
        public CategoriesController(AppDbContext appDbContext)
        {
            this.appDbContext = appDbContext;
        }
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var cat = await appDbContext.Categories.ToListAsync();
            return View(cat);
        }

        [HttpGet]
        public IActionResult Add()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Add(Category category)
        {
            if(ModelState.IsValid)
            {
                await appDbContext.Categories.AddAsync(category);
                await appDbContext.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int Id)
        {
            var Cat = await appDbContext.Categories.FindAsync(Id);
            return View(Cat);
        }

        [HttpPost]
        public async Task<IActionResult> Edit (Category category)
        {
            var Cat = await appDbContext.Categories.FindAsync(category.Id);

            if(Cat is not null)
            {
                Cat.Name = category.Name;

                await appDbContext.SaveChangesAsync();
                return RedirectToAction("Index");
            }

            return View();
        }
    }
}
