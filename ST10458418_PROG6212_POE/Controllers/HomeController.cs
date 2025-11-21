using Microsoft.AspNetCore.Mvc;

namespace ST10458418_PROG6212_POE.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Dashboard()
        {
            var role = HttpContext.Session.GetString("UserRole");
            if (role == "Coordinator") return RedirectToAction("Index", "Coordinator");
            if (role == "Admin") return RedirectToAction("Index", "Admin");
            return RedirectToAction("Index", "Claim");
        }
    }
}

