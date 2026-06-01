using Microsoft.AspNetCore.Mvc;
using StudentPortalMVC.Models;
using System.Linq;

namespace StudentPortalMVC.Controllers
{
    public class AuthController : Controller
    {
        private readonly ApplicationDbContext _context;

        // Constructor me DbContext ko inject kar rhe hain database use karne ke liye
        public AuthController(ApplicationDbContext context)
        {
            _context = context;
        }

        // 1. GET: Login Page dikhane ke liye
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        // 2. POST: Login Form Submit hone par chalega
        [HttpPost]
        public IActionResult Login(string username, string password, string role)
        {
            // Database me check kar rhe hain ki user valid hai ya nahi
            var user = _context.Users.FirstOrDefault(u => u.Username == username && u.Password == password && u.Role == role);

            if (user != null)
            {
                // Session me user ki details save kar rhe hain
                HttpContext.Session.SetString("UserRole", user.Role);
                HttpContext.Session.SetInt32("UserId", user.Id);
                HttpContext.Session.SetString("Username", user.Username);

                // Role ke hisab se sahi dashboard par bhejenge
                if (user.Role == "Admin")
                {
                    return RedirectToAction("Dashboard", "Admin");
                }
                else
                {
                    return RedirectToAction("Profile", "Student");
                }
            }

            // Agar login fail hua toh error message
            ViewBag.Error = "Invalid username, password, or role!";
            return View();
        }

        // 3. GET: Registration Page dikhane ke liye
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        // 4. POST: Registration Form Submit hone par chalega
        [HttpPost]
        public IActionResult Register(User user)
        {
            // Check karna ki username pehle se exist toh nahi karta
            var existingUser = _context.Users.Any(u => u.Username == user.Username);
            if (existingUser)
            {
                ViewBag.Error = "The username is already taken!";
                return View();
            }

            if (ModelState.IsValid)
            {
                user.Role = "Student"; // Registration sirf Student ka hoga
                user.IsApproved = false; // Naya user hamesha 'Not Verified' rahega

                _context.Users.Add(user);
                _context.SaveChanges(); // Database me save ho gaya

                return RedirectToAction("Login");
            }

            return View(user);
        }

        // 5. GET: Logout karne ke liye
        public IActionResult Logout()
        {
            HttpContext.Session.Clear(); // Session saaf
            return RedirectToAction("Login");
        }
    }
}