using ATM_system_real.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using System.Text.Json;

namespace ATM_system_real.Controllers
{
    public class AccountController : Controller
    {
        public IActionResult Dashboard()
        {
            var userJson = HttpContext.Session.GetString("User");
            if (string.IsNullOrEmpty(userJson))
                return RedirectToAction("Login", "Auth");

            var user = JsonSerializer.Deserialize<User>(userJson);
            return View(user);
        }

        public IActionResult Balance()
        {
            var userJson = HttpContext.Session.GetString("User");
            if (string.IsNullOrEmpty(userJson))
                return RedirectToAction("Login", "Auth");

            var user = JsonSerializer.Deserialize<User>(userJson);
            return View(user.Account);
        }

        [HttpGet]
        public IActionResult Withdraw() => View();

        [HttpPost]
        public IActionResult Withdraw(decimal amount)
        {
            var userJson = HttpContext.Session.GetString("User");
            if (string.IsNullOrEmpty(userJson))
                return RedirectToAction("Login", "Auth");

            var user = JsonSerializer.Deserialize<User>(userJson);

            if (amount <= user.Account.Balance)
            {
                user.Account.Balance -= amount;
                ViewBag.Message = "Withdraw successful!";
            }
            else
            {
                ViewBag.Message = "Insufficient balance!";
            }

     
            HttpContext.Session.SetString("User", JsonSerializer.Serialize(user));

            return View();
        }

        [HttpGet]
        public IActionResult Deposit() => View();

        [HttpPost]
        public IActionResult Deposit(decimal amount)
        {
            var userJson = HttpContext.Session.GetString("User");
            if (string.IsNullOrEmpty(userJson))
                return RedirectToAction("Login", "Auth");

            var user = JsonSerializer.Deserialize<User>(userJson);

            user.Account.Balance += amount;
            ViewBag.Message = "Deposit successful!";

         
            HttpContext.Session.SetString("User", JsonSerializer.Serialize(user));

            return View();
        }
    }
}
