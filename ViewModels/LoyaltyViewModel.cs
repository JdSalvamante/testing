using System.ComponentModel.DataAnnotations;

namespace VINTA_VIP_Module.ViewModels
{
    public class LoyaltyViewModel
    {
        [Required]
        [Range(0.01, 1000000)]
        public decimal Amount { get; set; }

        [Required]
        [Range(1, 100000)]
        [Display(Name = "Equivalent Points")]
        public int EquivalentPoints { get; set; }

        public int? TierId { get; set; }

        [StringLength(50)]
        [Display(Name = "Tier Name")]
        public string? TierName { get; set; }

        [Range(0, 10000000)]
        [Display(Name = "Credit Limit")]
        public decimal CreditLimit { get; set; }

        [Range(0, 100)]
        [Display(Name = "Discount Percentage")]
        public decimal DiscountPercentage { get; set; }
    }
}
