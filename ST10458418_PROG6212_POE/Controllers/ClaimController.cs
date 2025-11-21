using Microsoft.AspNetCore.Mvc;
using ST10458418_PROG6212_POE.Data;
using ST10458418_PROG6212_POE.Models;
using ST10458418_PROG6212_POE.Services;

namespace ST10458418_PROG6212_POE.Controllers
{
    public class ClaimController : Controller
    {
        private readonly ClaimService _claimService;
        private readonly AppDbContext _db;

        public ClaimController(ClaimService claimService, AppDbContext db)
        {
            _claimService = claimService;
            _db = db;
        }

        public async Task<IActionResult> Index()
        {
            var uid = HttpContext.Session.GetInt32("UserId") ?? 0;
            var claims = await _claimService.GetLecturerClaimsAsync(uid);
            return View(claims);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Claim model, List<IFormFile> files, string claimMonth)
        {
            var uid = HttpContext.Session.GetInt32("UserId") ?? 1;
            // parse month input (yyyy-MM)
            if (!string.IsNullOrEmpty(claimMonth) && DateTime.TryParse(claimMonth + "-01", out DateTime dt))
            {
                model.ClaimMonth = dt;
            }
            else
            {
                model.ClaimMonth = DateTime.UtcNow;
            }

            model.LecturerId = uid;
            await _claimService.CreateClaimAsync(model, files);
            TempData["Message"] = "Claim submitted";
            return RedirectToAction("Index");
        }

        public IActionResult Details(int id)
        {
            var claim = _db.Claims.FirstOrDefault(c => c.ClaimId == id);
            if (claim == null) return NotFound();
            return View(claim);
        }
    }
}
