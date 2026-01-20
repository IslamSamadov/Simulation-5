using System.ComponentModel.DataAnnotations;

namespace Cafe.ViewModels
{
    public class RegisterVM
    {
        [MinLength(3, ErrorMessage = "Qisadir")]
        [MaxLength(30, ErrorMessage = "Uzundir")]
        [Required]
        public string FullName { get; set; }
        [Required]
        public string UserName { get; set; }
        [DataType(DataType.Password)]
        [Required]
        public string Password { get; set; }
        [DataType(DataType.Password)]
        [Compare(nameof(Password))]
        [Required]
        public string ConfirmPassword { get; set; }

    }
}
