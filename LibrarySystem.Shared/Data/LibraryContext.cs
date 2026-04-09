using Microsoft.EntityFrameworkCore;
using LibrarySystem.Shared.Models;

namespace LibrarySystem.Shared.Data
{
    public class LibraryContext : DbContext
    {
        public LibraryContext(DbContextOptions<LibraryContext> options) : base(options)
        {
        }

        public DbSet<Book> Books { get; set; }
        public DbSet<MemberType> MemberTypes { get; set; }
        public DbSet<Member> Members { get; set; }
        public DbSet<Transaction> Transactions { get; set; }
        public DbSet<AppUser> AppUsers { get; set; }
        public DbSet<UserAccess> UserAccesses { get; set; }
        public DbSet<AcquisitionOrder> AcquisitionOrders { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Configure unique index for Book AccessionNo
            modelBuilder.Entity<Book>()
                .HasIndex(b => b.AccessionNo)
                .IsUnique();

            // Configure unique index for AppUser Username
            modelBuilder.Entity<AppUser>()
                .HasIndex(u => u.Username)
                .IsUnique();

            // Configure Composite Key for UserAccess
            modelBuilder.Entity<UserAccess>()
                .HasKey(ua => new { ua.UserId, ua.ModuleName });

            // Seed Data for MemberType
            modelBuilder.Entity<MemberType>().HasData(
                new MemberType { Id = 1, Name = "Student", MaxBooksAllowed = 5, BorrowDurationDays = 14, DailyFineAmount = 1.0m },
                new MemberType { Id = 2, Name = "Faculty", MaxBooksAllowed = 10, BorrowDurationDays = 30, DailyFineAmount = 0.5m },
                new MemberType { Id = 3, Name = "Scholar", MaxBooksAllowed = 8, BorrowDurationDays = 20, DailyFineAmount = 1.0m },
                new MemberType { Id = 4, Name = "External", MaxBooksAllowed = 3, BorrowDurationDays = 7, DailyFineAmount = 2.0m }
            );

            // Seed Data for default SuperAdmin
            modelBuilder.Entity<AppUser>().HasData(
                new AppUser 
                { 
                    Id = 1, 
                    Username = "admin", 
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("root"), 
                    IsSuperAdmin = true 
                }
            );

            base.OnModelCreating(modelBuilder);
        }
    }
}
