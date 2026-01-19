using Cafe.Models.Base;

namespace Cafe.Models
{
    public class Worker: BaseEntity
    {
        public string Name { get; set; }
        public string ImageURL { get; set; }
        public int PositionId { get; set; }
        public Job Position {  get; set; }
    }
}
