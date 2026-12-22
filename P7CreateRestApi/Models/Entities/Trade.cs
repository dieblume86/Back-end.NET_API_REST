using System.ComponentModel.DataAnnotations.Schema;

namespace Dot.Net.WebApi.Models.Entities
{
    public class Trade
    {
        public int Id { get; set; }

        public string? AccountId { get; set; }

        public decimal? BuyQuantity { get; set; }
        public decimal? SellQuantity { get; set; }
        public decimal? BuyPrice { get; set; }
        public decimal? SellPrice { get; set; }
        public DateTimeOffset? TradeDate { get; set; }
        public string TradeSecurity { get; set; }
        public string TradeStatus { get; set; }

        public string? TraderId { get; set; }

        public string Benchmark { get; set; }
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