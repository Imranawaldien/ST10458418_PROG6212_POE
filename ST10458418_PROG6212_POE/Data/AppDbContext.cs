using Microsoft.EntityFrameworkCore;
using ST10458418_PROG6212_POE.Models;


namespace ST10458418_PROG6212_POE.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Lecturer> Lecturers { get; set; }
        public DbSet<Claim> Claims { get; set; }
        public DbSet<ClaimAttachment> ClaimAttachments { get; set; }
        public DbSet<Approval> Approvals { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Seed users (lecturer, coordinator, hr/admin)
            modelBuilder.Entity<Lecturer>().HasData(
                new Lecturer { LecturerId = 1, Email = "lecturer1@vc.ac.za", PasswordHash = BCrypt.Net.BCrypt.HashPassword("LectPass1!"), FirstName = "Jane", LastName = "Lecturer", Role = "Lecturer" },
                new Lecturer { LecturerId = 2, Email = "coord1@vc.ac.za", PasswordHash = BCrypt.Net.BCrypt.HashPassword("CoordPass1!"), FirstName = "John", LastName = "Coordinator", Role = "Coordinator" },
                new Lecturer { LecturerId = 3, Email = "hr1@vc.ac.za", PasswordHash = BCrypt.Net.BCrypt.HashPassword("HRPass1!"), FirstName = "Mary", LastName = "HR", Role = "Admin" }
            );

            base.OnModelCreating(modelBuilder);
        }
    }
}
