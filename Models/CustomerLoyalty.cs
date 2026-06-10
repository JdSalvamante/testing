using System.ComponentModel.DataAnnotations;

namespace VINTA_VIP_Module.Models
{
    public class CustomerLoyalty
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string CustomerNumber { get; set; } = string.Empty;

        [Required]
        [StringLength(200)]
        public string CustomerName { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string MembershipTier { get; set; } = string.Empty;

        [Required]
        public int AvailablePoints { get; set; }

        [Required]
        [StringLength(20)]
        public string Status { get; set; } = "Active";
    }
}
