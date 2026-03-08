using ASP_Starbucks.Services.Kdf;
using Microsoft.EntityFrameworkCore;

namespace UrlShortener_v1.Data
{
    public class DataContext : DbContext
    {
        private readonly IKdfService _kdfService;

        public DbSet<Entities.User> Users { get; set; }
        public DbSet<Entities.Url> Urls { get; set; }
        public DbSet<Entities.Role> Roles { get; set; }

        public DataContext(DbContextOptions<DataContext> options, IKdfService kdfService) : base(options) { 
            _kdfService = kdfService;
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Entities.User>()
                .HasOne(u => u.Role)
                .WithMany()
                .HasForeignKey(u => u.RoleId);

            modelBuilder.Entity<Entities.Url>()
                .HasOne(u => u.User)
                .WithMany(u => u.Urls)
                .HasForeignKey(u => u.UserId);

            modelBuilder.Entity<Entities.User>()
                .Property(u => u.Name)
                .HasMaxLength(100)
                .IsRequired();



            // Seeding
            // roles
            modelBuilder.Entity<Entities.Role>()
                .HasData(
                    new Entities.Role
                    {
                        Id = 1,
                        Name = "admin",
                        Description = "Full access (create, delete all records)"
                    }
                );

            modelBuilder.Entity<Entities.Role>()
                .HasData(
                    new Entities.Role
                    {
                        Id = 2,
                        Name = "user",
                        Description = "Partial access (create, delete user's records)"
                    }
                );

            // Users
            // Admin
            string adminSalt = "10F3348842EC";
            string adminDk = _kdfService.Dk("admin", adminSalt);
            modelBuilder.Entity<Entities.User>()
                .HasData(
                    new Entities.User
                    {
                        Id = 1,
                        Name = "Admin",
                        RoleId = 1, // admin
                        RegisteredAt = new DateTime(2026, 3, 7),
                        Salt = adminSalt,
                        Dk = adminDk,
                    }
                );


            // users
            string user1Salt = "D7235525F88F";
            string user1Dk = _kdfService.Dk("user1", user1Salt);
            modelBuilder.Entity<Entities.User>()
                .HasData(
                    new Entities.User
                    {
                        Id = 2,
                        Name = "First user",
                        RoleId = 2, // user
                        RegisteredAt = new DateTime(2026, 3, 7),
                        Salt = user1Salt,
                        Dk = user1Dk,
                    }
                );
            
            string user2Salt = "5DB5004C969B";
            string user2Dk = _kdfService.Dk("user2", user2Salt);
            modelBuilder.Entity<Entities.User>()
                .HasData(
                    new Entities.User
                    {
                        Id = 3,
                        Name = "Second user",
                        RoleId = 2, // user
                        RegisteredAt = new DateTime(2026, 3, 7),
                        Salt = user2Salt,
                        Dk = user2Dk,
                    }
                );
        }
    }
}
