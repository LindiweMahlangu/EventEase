using System.Collections.Generic;

namespace EventEase.Models
{
    public class HomeIndexViewModel
    {
        public IEnumerable<Venue> Venues { get; set; }
        public IEnumerable<Booking> Bookings { get; set; }
    }
}
