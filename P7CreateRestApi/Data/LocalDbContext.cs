using Microsoft.EntityFrameworkCore;
using Dot.Net.WebApi.Models.Entities;

namespace Dot.Net.WebApi.Data
{
    public class LocalDbContext : DbContext
    {
        public LocalDbContext(DbContextOptions<LocalDbContext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
        }

        public DbSet<User> Users { get; set;}
        public DbSet<CurvePoint> CurvePoints { get; set; }
        public DbSet<RuleName> RuleNames { get; set; }
    }
}