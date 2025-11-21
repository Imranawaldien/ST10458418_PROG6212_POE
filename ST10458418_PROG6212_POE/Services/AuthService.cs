using System.Linq;
using ST10458418_PROG6212_POE.Data;
using ST10458418_PROG6212_POE.Models;

namespace ST10458418_PROG6212_POE.Services
{
    public class AuthService
    {
        private readonly AppDbContext _db;
        public AuthService(AppDbContext db) { _db = db; }

        public Lecturer Authenticate(string email, string password)
        {
            var user = _db.Lecturers.SingleOrDefault(u => u.Email == email);
            if (user == null) return null;
            return BCrypt.Net.BCrypt.Verify(password, user.PasswordHash) ? user : null;
        }
    }
}
