using Dot.Net.WebApi.Models.Entities;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.ComponentModel.DataAnnotations;

namespace Dot.Net.WebApi.Models.ViewModels
{
    public class BidListViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Le compte est obligatoire.")]
        public int? AccountId { get; set; }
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
        public int TraderId { get; set; }
        public string Book { get; set; }
        public string CreationName { get; set; }
        public DateTimeOffset? CreationDate { get; set; }
        public string RevisionName { get; set; }
        public DateTimeOffset? RevisionDate { get; set; }
        public string DealName { get; set; }
        public string DealType { get; set; }
        public string SourceListId { get; set; }
        public string Side { get; set; }


        [BindNever]
        public User? Account { get; set; }
        [BindNever]
        public User? Trader { get; set; }
    }
}
