using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Zadanie1.Models;

namespace Zadanie1.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Room> Rooms { get; set; } = null!;
        public DbSet<LocationPoint> LocationPoints { get; set; } = null!;
        public DbSet<RoomFile> RoomFiles { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Ensure Room cannot be deleted when it has LocationPoints
            builder.Entity<LocationPoint>()
                .HasOne(lp => lp.Room)
                .WithMany(r => r.LocationPoints)
                .HasForeignKey(lp => lp.RoomId)
                .OnDelete(DeleteBehavior.Restrict);

            // Configure RoomFiles: cascade delete files when Room is deleted
            builder.Entity<RoomFile>()
                .HasOne(rf => rf.Room)
                .WithMany(r => r.RoomFiles)
                .HasForeignKey(rf => rf.RoomId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
