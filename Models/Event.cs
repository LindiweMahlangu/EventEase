using System.ComponentModel.DataAnnotations;

namespace EventEase.Models
{
    public class Event
    {
        [Key]
        [Display(Name = "ID")]
        public int EventId { get; set; }

        [Required]
        [Display(Name = "Event Name")]
        public required string Name { get; set; }

        [Required]
        [Display(Name = "Start Date")]
        public DateTime StartDate { get; set; }

        [Required]
        [Display(Name = "End Date")]
        public DateTime EndDate { get; set; }

        [Required]
        public required string Description { get; set; }

        // Foreign Key - Venue
        public int VenueId { get; set; }
        public Venue? Venue { get; set; }

        // Foreign Key - EventType
        [Display(Name = "Event Type")]
        public int? EventTypeId { get; set; }
        public EventType? EventType { get; set; }

        public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
    }
}