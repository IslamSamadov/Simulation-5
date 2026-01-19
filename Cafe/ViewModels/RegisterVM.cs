using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace Cafe.ViewModels
{
    public class RegisterVM
    {
        [Required]
        [MaxLength(30, ErrorMessage = "Max 30 symbol!")]
        public string Name { get; set; }
        [Required]
        [MaxLength(15, ErrorMessage = "Max 15 symbol!")]
        public string UserName { get; set; }
        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; }
        [Required]
        [DataType(DataType.Password)]
        [Compare(nameof(Password), ErrorMessage = "Passwords must be same!")]
        public string ConfirmPassword { get; set; }
    }
}
