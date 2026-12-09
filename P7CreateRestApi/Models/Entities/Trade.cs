namespace Dot.Net.WebApi.Models.Entities
{
    public class Trade
    {
        public int Id { get; set; }
        //public int TradeId { get; set; }
        public int? UserId { get; set; }
        //public string Account{ get; set; }
        //public string AccountType{ get; set; }    //Via User Role
        public decimal? BuyQuantity { get; set; }
        //public double? BuyQuantity{ get; set; }
        public decimal? SellQuantity { get; set; }
        //public double? SellQuantity{ get; set; }
        public decimal? BuyPrice { get; set; }
        //public  double? BuyPrice{ get; set; }
        public decimal? SellPrice { get; set; }
        //public double? SellPrice{ get; set; }
        public DateTimeOffset? TradeDate{ get; set; }
        public string TradeSecurity{ get; set; }    //??
        public string TradeStatus{ get; set; }  //Enum?
        public string Trader{ get; set; }   //User?
        public string Benchmark{ get; set; }    //Enity?
        public string Book{ get; set; } //Enity?
        public string CreationName{ get; set; }
        public DateTimeOffset? CreationDate{ get; set; }
        public string RevisionName{ get; set; }
        public DateTimeOffset? RevisionDate{ get; set; }
        public string DealName { get; set; }    //Entity?
        public string DealType { get; set; }    //Enum?
        public string SourceListId { get; set; }    //??
        public string Side { get; set; }    //??
    }
}