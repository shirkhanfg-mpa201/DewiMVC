using DewiMVC.Models.Common;

namespace DewiMVC.Models
{
    public class Team: BaseEntity
    {
        public string FullName { get; set; }

        public string ImageUrl { get; set; }

        public int PositionId { get; set; }

        public Position Position { get; set; }
    }
}
