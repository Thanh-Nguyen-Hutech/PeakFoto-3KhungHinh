using System.ComponentModel.DataAnnotations;

namespace PeakFoto.Models
{
    public class Booking
    {
        [Key]
        public int Id { get; set; }
        public string CustomerId { get; set; } = string.Empty;
        public AppUser Customer { get; set; } = null!;

        public string? PhotographerId { get; set; } 
        public AppUser? Photographer { get; set; }

        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public string ServiceType { get; set; } = string.Empty; 
        public DateTime ShootingDate { get; set; }
        public string Location { get; set; } = string.Empty;

        public decimal MinPrice { get; set; }
        public decimal MaxPrice { get; set; }

        public bool IncludeMakeup { get; set; }
        public bool IncludeStudio { get; set; }

        public string Status { get; set; } = "Pending";

    }
}
