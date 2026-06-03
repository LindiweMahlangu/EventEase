namespace EventEase.Models
{
    public class BookingViewModel
    {
        public int BookingId { get; set; }
        public DateTime BookingDate { get; set; }
        public string Status { get; set; } = string.Empty;

        // Event details
        public string EventName { get; set; } = string.Empty;
        public DateTime EventStartDate { get; set; }
        public DateTime EventEndDate { get; set; }
        public string EventDescription { get; set; } = string.Empty;
        public string EventTypeName { get; set; } = string.Empty;

        // Venue details
        public string VenueName { get; set; } = string.Empty;
        public string VenueAddress { get; set; } = string.Empty;
        public string VenueCapacity { get; set; } = string.Empty;
        public string VenueImage { get; set; } = string.Empty;
        public bool VenueAvailable { get; set; }
    }
}