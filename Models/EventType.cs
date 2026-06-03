using System.ComponentModel.DataAnnotations;

namespace EventEase.Models
{
    public class EventType
    {
        [Key]
        public int EventTypeId { get; set; }

        [Required]
        [Display(Name = "Event Type")]
        public required string Name { get; set; }

        // Navigation property
        public ICollection<Event> Events { get; set; } = new List<Event>();
    }
}
