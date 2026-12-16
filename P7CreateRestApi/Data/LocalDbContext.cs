using Microsoft.EntityFrameworkCore;
using Dot.Net.WebApi.Models.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

namespace Dot.Net.WebApi.Data
{
    public class LocalDbContext : IdentityDbContext<User>
    {
        public LocalDbContext(DbContextOptions<LocalDbContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
        }

        public DbSet<CurvePoint> CurvePoints { get; set; }
        public DbSet<RuleName> RuleNames { get; set; }
    }
}