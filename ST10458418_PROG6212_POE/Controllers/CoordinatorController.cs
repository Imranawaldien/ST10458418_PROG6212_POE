using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ST10458418_PROG6212_POE.Data;

namespace ST10458418_PROG6212_POE.Controllers
{
    public class CoordinatorController : Controller
    {
        private readonly AppDbContext _db;
        public CoordinatorController(AppDbContext db) { _db = db; }

        public IActionResult Index()
        {
            var pending = _db.Claims.Include(c => c.Lecturer).Where(c => c.Status == "PENDING").OrderBy(c => c.CreatedAt).ToList();
            return View(pending);
        }

        public IActionResult Review(int id)
        {
            var claim = _db.Claims.Include(c => c.Attachments).Include(c => c.Lecturer).FirstOrDefault(c => c.ClaimId == id);
            if (claim == null) return NotFound();
            return View(claim);
        }

        [HttpPost]
        public IActionResult Action(int claimId, string action, string comments)
        {
            var claim = _db.Claims.FirstOrDefault(c => c.ClaimId == claimId);
            if (claim == null) return NotFound();
            claim.Status = (action == "APPROVE") ? "APPROVED" : "REJECTED";

            _db.Approvals.Add(new Models.Approval
            {
                ClaimId = claim.ClaimId,
                ReviewerId = HttpContext.Session.GetInt32("UserId") ?? 0,
                ReviewerEmail = HttpContext.Session.GetString("UserEmail"),
                Action = claim.Status,
                Comments = comments
            });
            _db.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
