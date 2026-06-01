using Microsoft.AspNetCore.Mvc;
using StudentPortalMVC.Models;
using Microsoft.AspNetCore.Http;
using System.Linq;

namespace StudentPortalMVC.Controllers
{
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }

        // 1. GET: Admin Dashboard (Saare Students ki List dikhane ke liye)
        [HttpGet]
        public IActionResult Dashboard()
        {
            // Session Check: Sirf Admin hi is page par aa sake
            var role = HttpContext.Session.GetString("UserRole");
            if (role != "Admin")
            {
                return RedirectToAction("Login", "Auth");
            }

            // Database se sirf 'Student' role waale users ki list nikalna
            var students = _context.Users.Where(u => u.Role == "Student").ToList();
            return View(students);
        }

        // 2. POST: Student ko Approve/Verify karne ke liye (Put Request Equivalent)
        [HttpPost]
        public IActionResult ApproveStudent(int id)
        {
            var role = HttpContext.Session.GetString("UserRole");
            if (role != "Admin")
            {
                return RedirectToAction("Login", "Auth");
            }

            // Student ko id se dhoondna
            var student = _context.Users.FirstOrDefault(u => u.Id == id);
            if (student != null)
            {
                // Status ko True (Approved) kar dena
                student.IsApproved = true;
                _context.SaveChanges();
            }

            // Approval ke baad wapas dashboard par list refresh ho jayegi
            return RedirectToAction("Dashboard");
        }
    }
}