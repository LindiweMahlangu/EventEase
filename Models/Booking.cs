
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EventEase.Models
{
    public class Booking
    {
        [Key]
        [Display(Name = "ID")]
        public int BookingId { get; set; }

        //Foreign Keys (match navigation properties)
        [Required]
        public int EventId { get; set; }

        [Required]
        public int VenueId { get; set; }

        [Required]
        [Display(Name = "Booking date")]
        public DateTime BookingDate { get; set; }

        
        public string Status { get; set; } = string.Empty;

        // Navigation Properties

        [ForeignKey(nameof(EventId))]
        public Event? Event { get; set; }

        [ForeignKey(nameof(VenueId))]
        public Venue? Venue { get; set; }

    }
}

