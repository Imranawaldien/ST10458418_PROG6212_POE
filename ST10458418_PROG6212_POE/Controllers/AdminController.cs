using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ST10458418_PROG6212_POE.Data;

namespace ST10458418_PROG6212_POE.Controllers
{
    public class AdminController : Controller
    {
        private readonly AppDbContext _db;
        public AdminController(AppDbContext db) { _db = db; }

        public IActionResult Index()
        {
            var all = _db.Claims.Include(c => c.Lecturer).ToList();
            return View(all);
        }

        public IActionResult ExportCsv()
        {
            var claims = _db.Claims.Include(c => c.Lecturer).ToList();
            var csv = "ClaimId,LecturerEmail,Month,Hours,Status,CreatedAt\n";
            foreach (var c in claims)
            {
                csv += $"{c.ClaimId},{c.Lecturer?.Email},{c.ClaimMonth:yyyy-MM},{c.Hours},{c.Status},{c.CreatedAt:O}\n";
            }
            var bytes = System.Text.Encoding.UTF8.GetBytes(csv);
            return File(bytes, "text/csv", "claims_export.csv");
        }
    }
}
