using PeakFoto.Models.PeakFoto.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PeakFoto.Models
{
    public class Post
    {
        [Key]
        public int Id { get; set; }
        public required string Title { get; set; }

        public string? Description { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public required string PhotographerId { get; set; }

        [ForeignKey("PhotographerId")]
        public virtual AppUser Photographer { get; set; } = null!;

        public virtual ICollection<Photo> Photos { get; set; } = new List<Photo>();
        public virtual ICollection<Like> Likes { get; set; } = new List<Like>();
        public virtual ICollection<Comment> Comments { get; set; } = new List<Comment>();
    }
}