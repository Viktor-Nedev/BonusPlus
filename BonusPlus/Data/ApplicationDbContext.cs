using BonusPlus.Data.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace BonusPlus.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<EventType> EventTypes { get; set; }
        public DbSet<WorkEvent> WorkEvents { get; set; }
        public DbSet<AnnualBonus> AnnualBonuses { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Два вида събития не могат да имат едно и също име.
            builder.Entity<EventType>()
                .HasIndex(t => t.Name)
                .IsUnique();

            // Restrict: запис с история не се изтрива. Освен това WorkEvent сочи два пъти
            // към потребител, а SQL Server не позволява два пътя за каскадно изтриване.
            builder.Entity<WorkEvent>()
                .HasOne(e => e.Employee)
                .WithMany()
                .HasForeignKey(e => e.EmployeeId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<WorkEvent>()
                .HasOne(e => e.CreatedBy)
                .WithMany()
                .HasForeignKey(e => e.CreatedById)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<WorkEvent>()
                .HasOne(e => e.EventType)
                .WithMany(t => t.WorkEvents)
                .HasForeignKey(e => e.EventTypeId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<AnnualBonus>()
                .HasOne(b => b.Employee)
                .WithMany()
                .HasForeignKey(b => b.EmployeeId)
                .OnDelete(DeleteBehavior.Restrict);

            // Най-много един бонус за служител и година.
            builder.Entity<AnnualBonus>()
                .HasIndex(b => new { b.EmployeeId, b.Year })
                .IsUnique();
        }
    }
}
