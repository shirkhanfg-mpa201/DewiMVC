using DewiMVC.Models.Common;

namespace DewiMVC.Models
{
    public class Position: BaseEntity
    {
        public string Name { get; set; }
        public ICollection<Team> Teams { get; set; }
    }
}
