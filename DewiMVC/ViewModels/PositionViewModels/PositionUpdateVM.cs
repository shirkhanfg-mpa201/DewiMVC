using Microsoft.Build.Framework;

namespace DewiMVC.ViewModels.PositionViewModels
{
    public class PositionUpdateVM
    {
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
    }
}
