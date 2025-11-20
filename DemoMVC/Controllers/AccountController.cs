using DemoMVC.Data;
using DemoMVC.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DemoMVC.Controllers
{
    public class AccountController : Controller
    {
        private AppDbContext appDbContext;
        public AccountController(AppDbContext appDbContext)
        {
            this.appDbContext = appDbContext;
        }
        
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = await appDbContext.Users
                        .FirstOrDefaultAsync(x => x.UserName == model.UserName &&
                                                  x.Password == model.Password);

            if (user == null)
            {
                ViewBag.Error = "Invalid username or password";
                return View(model);
            }

            // Store session
            HttpContext.Session.SetString("UserName", user.UserName);

            return RedirectToAction("Index", "Products");
        }

    }
}
