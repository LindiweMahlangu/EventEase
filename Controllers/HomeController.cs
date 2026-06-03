using EventEase.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EventEase.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDBContext _context;

        public HomeController(ApplicationDBContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            ViewData["Title"] = "Dashboard";
            ViewData["TotalVenues"] = await _context.Venues.CountAsync();
            ViewData["TotalEvents"] = await _context.Events.CountAsync();
            ViewData["TotalBookings"] = await _context.Bookings.CountAsync();
            ViewData["Cancelled"] = await _context.Bookings
                                            .CountAsync(b => b.Status == "Cancelled");

            ViewData["RecentBookings"] = await _context.Bookings
                .Include(b => b.Event)
                .Include(b => b.Venue)
                .OrderByDescending(b => b.BookingDate)
                .Take(4)
                .ToListAsync();

            ViewData["UpcomingEvents"] = await _context.Events
                .Include(e => e.EventType)
                .Where(e => e.StartDate >= DateTime.Today)
                .OrderBy(e => e.StartDate)
                .Take(4)
                .ToListAsync();

            return View();
        }
    }
}
