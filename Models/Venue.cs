using System.ComponentModel.DataAnnotations;

namespace EventEase.Models
{
    public class Venue
    {
        [Key]
        [Display(Name = "Venue ID")]
        public int VanueId { get; set; }

        [Required]
        [Display(Name = "Venue Name")]
        public required string Name { get; set; }

        [Required]
        [Display(Name = "Venue Address")]
        public required string Address { get; set; }

        [Required]
        [Display(Name = "Venue Capacity")]
        public required string Capacity { get; set; }

        [Display(Name = "Image")]
        public string Image { get; set; } = string.Empty;

        public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
    }
}
