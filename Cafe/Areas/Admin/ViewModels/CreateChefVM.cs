using System.ComponentModel.DataAnnotations;

namespace Cafe.Areas.Admin.ViewModels
{
    public class CreateChefVM
    {
        [MaxLength(20, ErrorMessage = "UZundur")]
        public string Name { get; set; }
        public string Category { get; set; }
        public IFormFile Image { get; set; }
    }
}
