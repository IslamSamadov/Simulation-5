using Cafe.Models.Base;

namespace Cafe.Models
{
    public class Worker: BaseEntity
    {
        public string Name { get; set; }
        public string? ImageURL { get; set; }
        public string Position { get; set; }
    }
}
