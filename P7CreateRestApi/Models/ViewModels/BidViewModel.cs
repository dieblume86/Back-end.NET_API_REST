using Dot.Net.WebApi.Models.Entities;
using Dot.Net.WebApi.Models.Enums;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.ComponentModel.DataAnnotations;

namespace Dot.Net.WebApi.Models.ViewModels
{
    public class BidViewModel
    {
        public int Id { get; set; }
        public int? UserId { get; set; }
        public EBidType BidType { get; set; }
        public decimal? BidQuantity { get; set; }
        public decimal? AskQuantity { get; set; }
        public decimal? BidPrice { get; set; }
        public decimal? AskPrice { get; set; }
        public string Benchmark { get; set; }
        public DateTimeOffset? BidDate { get; set; }
        public string Commentary { get; set; }
        public string BidSecurity { get; set; }
        public EBidStatus BidStatus { get; set; }
        public int TraderId { get; set; }
        public string Book { get; set; } 
        public string CreationBy { get; set; } 
        public DateTimeOffset? CreationDate { get; set; }
        public string RevisionName { get; set; }
        public DateTimeOffset? RevisionDate { get; set; }
        public string DealName { get; set; }   
        public string DealType { get; set; }   
        public string SourceListId { get; set; }   
        public string Side { get; set; }  


        [BindNever]
        public User? User { get; set; }
        [BindNever]
        public User? Trader { get; set; }
    }
}
