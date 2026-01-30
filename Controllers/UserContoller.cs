using Microsoft.AspNetCore.Mvc;
using System.Linq;
using TrainingManagementSystem.Models;
namespace TrainingManagementSystem.Controllers
{
    public class UserController : Controller
    {
        private readonly FakeDbContext _context;
        public UserController(FakeDbContext context)
        {
            _context = context;
        }
        // GET: /User/Register
        public IActionResult Register()
        {
            return View();
        }
        // POST: /User/Register
        [HttpPost]
        public IActionResult Register(User user)
        {
            if (ModelState.IsValid)
            {
                user.Id = _context.Users.Count + 1;
                _context.Users.Add(user);
                return RedirectToAction("Login");
            }
            return View(user);
        }
        // GET: /User/Login
        public IActionResult Login()
        {
            return View();
        }
        // POST: /User/Login
        [HttpPost]
        public IActionResult Login(string email, string password)
        {
            var user = _context.Users.FirstOrDefault(u => u.Email == email && u.Password == password);
            if (user != null)
            {
                // For simplicity, no authentication cookie is set
                return RedirectToAction("Index", "Training");
            }
            ModelState.AddModelError("", "Invalid email or password");
            return View();
        }
    }
}