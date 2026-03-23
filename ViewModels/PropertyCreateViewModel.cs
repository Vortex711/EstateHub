using EstateHub.Models;
using System.ComponentModel.DataAnnotations;

namespace EstateHub.ViewModels
{
    public class PropertyCreateViewModel
    {
        [Required]
        public string Title { get; set; } = null!;

        [Required]
        public string Description { get; set; } = null!;

        [Required]
        public decimal Price { get; set; }

        [Required]
        public string Location { get; set; } = null!;

        public List<IFormFile>? ImageFiles { get; set; }

        [Required]
        public PropertyType PropertyType { get; set; } 
    }
}
