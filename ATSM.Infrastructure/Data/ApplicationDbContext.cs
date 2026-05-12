using ATSM.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ATSM.Infrastructure.Data
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>(options)
    {
        public DbSet<RefreshToken> RefreshTokens { get; set; }
        public DbSet<Attendance> Attendances { get; set; }
        public DbSet<Timesheet> Timesheets { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Configure renaming default table names
            builder.Entity<ApplicationUser>(e => e.ToTable("Users"));
            builder.Entity<IdentityRole<Guid>>(e => e.ToTable("Roles"));
            builder.Entity<IdentityUserRole<Guid>>(e => e.ToTable("UserRoles"));
            builder.Entity<IdentityUserClaim<Guid>>(e => e.ToTable("UserClaims"));
            builder.Entity<IdentityUserLogin<Guid>>(e => e.ToTable("UserLogins"));
            builder.Entity<IdentityUserToken<Guid>>(e => e.ToTable("UserTokens"));
            builder.Entity<IdentityRoleClaim<Guid>>(e => e.ToTable("RoleClaims"));

            // Configure only active users visible on admin UI
            // Only database manager/administrator can activate the deactivated user/account
            builder.Entity<ApplicationUser>(entity =>
            {
                entity.Property(e => e.IsActive)
                    .HasDefaultValue(true);
            });

            // Configure Refresh token entity
            builder.Entity<RefreshToken>(entity =>
            {
                entity.HasKey(rt => rt.Id);
                entity.HasIndex(rt => rt.Token).IsUnique();
                entity.HasOne(rt => rt.User)
                      .WithMany()
                      .HasForeignKey(rt => rt.UserId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // Configure Timesheet entity
            builder.Entity<Timesheet>(entity =>
            {
                entity.HasIndex(t => new { t.UserId, t.Date });
                entity.Property(t => t.Duration)
                      .HasPrecision(18, 2); // 18 total digits, 2 decimal places
                entity.HasQueryFilter(t => !t.IsDeleted);
            });

            // Configure Attendance entity
            builder.Entity<Attendance>(entity =>
            {
                entity.HasIndex(a => new { a.UserId, a.Date }).IsUnique();
            });
        }
    }
}