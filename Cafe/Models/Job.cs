using Cafe.Models.Base;

namespace Cafe.Models
{
    public class Job:BaseEntity
    {
        public string Title { get; set; }
        public List<Worker> Workers { get; set; }
    }
}
