using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EstateHub.Models
{
    public class PropertyImage
    {
        public int Id { get; set; }

        [Required]
        public string ImageUrl { get; set; } = null!;
        public int PropertyId { get; set; }
        public Property Property { get; set; } = null!;

    }
}
