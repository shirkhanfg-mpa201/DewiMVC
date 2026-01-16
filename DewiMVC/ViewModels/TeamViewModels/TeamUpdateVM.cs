using System.ComponentModel.DataAnnotations;

namespace DewiMVC.ViewModels.TeamViewModels
{
    public class TeamUpdateVM
    {
        [Required]
        public int Id { get; set; }
        [Required, MinLength(3)]
        public string FullName { get; set; }
        [Required]
        public IFormFile? ImageUrl { get; set; }
        [Required]
        public int PositionId { get; set; }
    }
}
