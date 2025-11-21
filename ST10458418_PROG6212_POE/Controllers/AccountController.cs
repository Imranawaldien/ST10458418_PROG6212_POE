using Microsoft.AspNetCore.Mvc;
using ST10458418_PROG6212_POE.Services;

namespace ST10458418_PROG6212_POE.Controllers
{
    public class AccountController : Controller
    {
        private readonly AuthService _auth;
        public AccountController(AuthService auth) { _auth = auth; }

        public IActionResult Login() => View();

        [HttpPost]
        public IActionResult Login(string email, string password)
        {
            var user = _auth.Authenticate(email, password);
            if (user == null)
            {
                ViewBag.Error = "Invalid credentials";
                return View();
            }
            HttpContext.Session.SetInt32("UserId", user.LecturerId);
            HttpContext.Session.SetString("UserEmail", user.Email);
            HttpContext.Session.SetString("UserRole", user.Role);
            return RedirectToAction("Dashboard", "Home");
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}
