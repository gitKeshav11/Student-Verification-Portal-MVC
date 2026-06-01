using Microsoft.AspNetCore.Mvc;
using StudentPortalMVC.Models;
using Microsoft.AspNetCore.Http;
using System.IO;
using System.Linq;

namespace StudentPortalMVC.Controllers
{
    public class StudentController : Controller
    {
        private readonly ApplicationDbContext _context;

        public StudentController(ApplicationDbContext context)
        {
            _context = context;
        }

        // 1. GET: Student Profile Dashboard
        [HttpGet]
        public IActionResult Profile()
        {
            // Session se check karenge ki user logged in hai ya nahi
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return RedirectToAction("Login", "Auth");
            }

            // Database se student ki details nikalna
            var student = _context.Users.FirstOrDefault(u => u.Id == userId);
            return View(student);
        }

        // 2. GET: Document Upload Page
        [HttpGet]
        public IActionResult UploadDocument()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return RedirectToAction("Login", "Auth");
            }

            var student = _context.Users.FirstOrDefault(u => u.Id == userId);
            return View(student);
        }

        // 3. POST: Document File Handle karna
        [HttpPost]
        public IActionResult UploadDocument(IFormFile document)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return RedirectToAction("Login", "Auth");
            }

            var student = _context.Users.FirstOrDefault(u => u.Id == userId);

            if (document != null && document.Length > 0 && student != null)
            {
                // 'wwwroot/uploads' folder me file save karne ka setup
                var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");
                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }

                // File ka unique naam banana taaki override na ho
                var uniqueFileName = Guid.NewGuid().ToString() + "_" + Path.GetFileName(document.FileName);
                var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    document.CopyTo(fileStream);
                }

                // Database me path save karna (PUT action basically)
                student.DocumentPath = "/uploads/" + uniqueFileName;
                _context.SaveChanges();

                ViewBag.Success = "Document uploaded successfully!";
            }
            else
            {
                ViewBag.Error = "Please select a valid file.";
            }

            return View(student);
        }
    }
}