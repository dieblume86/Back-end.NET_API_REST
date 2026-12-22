using System.ComponentModel.DataAnnotations.Schema;

namespace Dot.Net.WebApi.Models.Entities
{
    public class BidList
    {
        public int Id { get; set; }

        public string? AccountId { get; set; }

        public string BidType { get; set; }

        public decimal? BidQuantity { get; set; }
        public decimal? AskQuantity { get; set; }
        public decimal? Bid { get; set; }
        public decimal? Ask { get; set; }

        public string Benchmark { get; set; }
        public DateTimeOffset? BidListDate { get; set; }
        public string Commentary { get; set; }
        public string BidSecurity { get; set; }
        public string BidStatus { get; set; }

        public string? TraderId { get; set; }

        public string Book { get; set; }
        public string CreationName { get; set; }
        public DateTimeOffset? CreationDate { get; set; }
        public string RevisionName { get; set; }
        public DateTimeOffset? RevisionDate { get; set; }
        public string DealName { get; set; }
        public string DealType { get; set; }
        public string SourceListId { get; set; }
        public string Side { get; set; }


        [ForeignKey(nameof(AccountId))]
        public User? Account { get; set; }

        [ForeignKey(nameof(TraderId))]
        public User? Trader { get; set; }
    }
}