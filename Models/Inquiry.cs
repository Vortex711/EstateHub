using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EstateHub.Models
{
    public class Inquiry
    {
        public int Id { get; set; }

        [Required]
        public string Message { get; set; } = null!;
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [Required]
        public string UserId { get; set; } = null!;

        [ForeignKey("UserId")]        
        public IdentityUser User { get; set; } = null!;

        [Required]
        public int PropertyId { get; set; }

        [ForeignKey("PropertyId")]
        public Property Property { get; set; } = null!;
    }
}
