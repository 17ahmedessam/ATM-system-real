using ATM_system_real.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using System.Text.Json;

namespace ATM_system_real.Controllers
{
    public class AuthController : Controller
    {
        // Fake Data for Example
        private static User user = new User
        {
            Id = 1,
            Username = "Ahmed",
            Pin = "1234",
            Account = new Account { Id = 1, Balance = 1000 }
        };

        [HttpGet]
        public IActionResult Login() => View();

        [HttpPost]
        public IActionResult Login(string username, string pin)
        {
            if (username == user.Username && pin == user.Pin)
            {
                // تخزين بيانات اليوزر في الـ Session (كـ JSON)
                HttpContext.Session.SetString("User", JsonSerializer.Serialize(user));
                return RedirectToAction("Dashboard", "Account");
            }

            ViewBag.Error = "Invalid Username or PIN!";
            return View();
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear(); // مسح كل الداتا من الـ Session
            return RedirectToAction("Login");
        }
    }
}
