using Microsoft.EntityFrameworkCore;

using PolicyMicroService.Domain.Models;

namespace PolicyMicroService.Infrastructure.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<Policy> Policies { get; set; }
        public DbSet<PolicyType> PolicyTypes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // One PolicyType has Many Policies
            modelBuilder.Entity<Policy>()
                .HasOne(p => p.PolicyType)
                .WithMany()
                .HasForeignKey(p => p.PolicyTypeId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}