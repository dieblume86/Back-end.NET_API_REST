using Dot.Net.WebApi.Models.Enums;

namespace Dot.Net.WebApi.Models.Entities
{
    public class Bid
    {
        public int Id { get; set; }
        //public int BidListId { get; set; }
        public int? UserId { get; set; }
        //public string Account { get; set; }   //Entity?

        public EBidType BidType { get; set; }
        //public string BidType { get; set; }

        public decimal? BidQuantity { get; set; }
        //public double? BidQuantity { get; set; }

        public decimal? AskQuantity { get; set; }
        //public double? AskQuantity { get; set; }

        public decimal? BidPrice { get; set; }
        //public double? Bid { get; set; }

        public decimal? AskPrice { get; set; }
        //public double? Ask { get; set; }
        
        public string Benchmark { get; set; }   // Entity?

        public DateTimeOffset? BidDate { get; set; }
        //public DateTimeOffset? BidListDate { get; set; }

        public string Commentary { get; set; }
        public string BidSecurity { get; set; }

        public EBidStatus BidStatus { get; set; }
        //public string BidStatus { get; set; }

        public int TraderId { get; set; }
        //public string Trader { get; set; }

        public string Book { get; set; }    // Entity?

        public string CreationBy { get; set; }  //User?
        //public string CreationName { get; set; }

        public DateTimeOffset? CreationDate { get; set; }
        public string RevisionName { get; set; }
        public DateTimeOffset? RevisionDate { get; set; }
        public string DealName { get; set; }    //Entity?
        public string DealType { get; set; }    //Enum?
        public string SourceListId { get; set; }    //??
        public string Side { get; set; }    //??


        public User? User { get; set; }
        public User? Trader { get; set; }
    }
}