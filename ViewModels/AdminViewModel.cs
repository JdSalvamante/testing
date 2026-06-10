using System.ComponentModel.DataAnnotations;

namespace VINTA_VIP_Module.ViewModels
{
    public class AdminViewModel
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        [Display(Name = "First Name")]
        public string FirstName { get; set; } = string.Empty;

        [StringLength(100)]
        [Display(Name = "Middle Name")]
        public string? MiddleName { get; set; }

        [Required]
        [StringLength(100)]
        [Display(Name = "Last Name")]
        public string LastName { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string Username { get; set; } = string.Empty;

        [StringLength(100)]
        [MinLength(8)]
        [DataType(DataType.Password)]
        public string? Password { get; set; }

        [StringLength(100)]
        [MinLength(8)]
        [DataType(DataType.Password)]
        [Display(Name = "Retype Password")]
        [Compare("Password", ErrorMessage = "Passwords do not match.")]
        public string? RetypePassword { get; set; }

        [StringLength(20)]
        public string Status { get; set; } = "Active";
    }
}
