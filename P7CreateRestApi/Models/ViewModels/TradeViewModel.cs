namespace Dot.Net.WebApi.Models.ViewModels
{
    public class TradeViewModel
    {
        public int Id { get; set; }
        public int? UserId { get; set; }
        public decimal? BuyQuantity { get; set; }
        public decimal? SellQuantity { get; set; }
        public decimal? BuyPrice { get; set; }
        public decimal? SellPrice { get; set; }
        public DateTimeOffset? TradeDate { get; set; }
        public string TradeSecurity { get; set; }
        public string TradeStatus { get; set; }
        public string Trader { get; set; }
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
    }
}
