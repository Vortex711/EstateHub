using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EstateHub.Models
{
    public class Property
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Title { get; set; } = null!;

        [Required]
        public string Description { get; set; } = null!;

        [Required]
        public decimal Price { get; set; }

        [Required]
        public string Location { get; set; } = null!;

        [Required]
        public PropertyType PropertyType { get; set; }

        public List<PropertyImage> Images { get; set; } = new();

        public DateTime CreatedAt { get; set; }

        [Required]
        public string AgentId { get; set; } = null!;

        [ForeignKey("AgentId")]
        public IdentityUser Agent { get; set; } = null!;

        public bool IsApproved { get; set; } = false;
    }
}
