using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VINTA_VIP_Module.Models
{
    public class LoyaltySetting
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }

        [Required]
        public int EquivalentPoints { get; set; }

        public DateTime UpdatedAt { get; set; } = DateTime.Now;
    }
}
