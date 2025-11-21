using Microsoft.EntityFrameworkCore;
using ST10458418_PROG6212_POE.Data;
using ST10458418_PROG6212_POE.Models;

namespace ST10458418_PROG6212_POE.Services
{
    public class ClaimService
    {
        private readonly AppDbContext _db;
        private readonly IWebHostEnvironment _env;

        public ClaimService(AppDbContext db, IWebHostEnvironment env)
        {
            _db = db;
            _env = env;
        }

        public async Task<Claim> CreateClaimAsync(Claim claim, List<IFormFile> files)
        {
            _db.Claims.Add(claim);
            await _db.SaveChangesAsync();

            if (files != null && files.Any())
            {
                var uploadsFolder = Path.Combine(_env.WebRootPath, "uploads");
                if (!Directory.Exists(uploadsFolder)) Directory.CreateDirectory(uploadsFolder);

                foreach (var file in files)
                {
                    var uniqueName = $"{Guid.NewGuid()}_{Path.GetFileName(file.FileName)}";
                    var full = Path.Combine(uploadsFolder, uniqueName);
                    using (var stream = new FileStream(full, FileMode.Create))
                    {
                        await file.CopyToAsync(stream);
                    }
                    _db.ClaimAttachments.Add(new ClaimAttachment
                    {
                        ClaimId = claim.ClaimId,
                        FileName = uniqueName,
                        OriginalFileName = file.FileName
                    });
                }
                await _db.SaveChangesAsync();
            }

            return claim;
        }

        public async Task<List<Claim>> GetLecturerClaimsAsync(int lecturerId)
        {
            return await _db.Claims.Include(c => c.Attachments).Where(c => c.LecturerId == lecturerId).OrderByDescending(c => c.CreatedAt).ToListAsync();
        }
    }
}
