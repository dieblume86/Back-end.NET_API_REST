using Microsoft.EntityFrameworkCore;
using Dot.Net.WebApi.Models.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

namespace Dot.Net.WebApi.Data
{
    public class LocalDbContext : IdentityDbContext<User>
    {
        public LocalDbContext(DbContextOptions<LocalDbContext> options) : base(options) { }

        public DbSet<BidList> BidLists { get; set; }
        public DbSet<CurvePoint> CurvePoints { get; set; }
        public DbSet<Rating> Ratings { get; set; }
        public DbSet<RuleName> RuleNames { get; set; }
        public DbSet<Trade> Trades { get; set; }


        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<BidList>()
               .HasOne(bidList => bidList.Account)
               .WithMany()
               .HasForeignKey(bidList => bidList.AccountId)
               .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<BidList>()
                .HasOne(bidList => bidList.Trader)
                .WithMany()
                .HasForeignKey(bidList => bidList.TraderId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.Entity<Trade>()
                .HasOne(trade => trade.Account)
                .WithMany()
                .HasForeignKey(trade => trade.AccountId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<Trade>()
                .HasOne(trade => trade.Trader)
                .WithMany()
                .HasForeignKey(trade => trade.TraderId)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}