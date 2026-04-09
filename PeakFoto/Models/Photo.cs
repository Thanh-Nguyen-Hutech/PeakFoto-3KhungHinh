using System.ComponentModel.DataAnnotations;

namespace PeakFoto.Models
{
    public class Photo
    {
        [Key]

        public int Id { get; set; }
        public int PostId { get; set; }
        public Post Post { get; set; } = null!;
        public string Url { get; set; } = string.Empty;
        public string? PublicId { get; set; }
    }
}
