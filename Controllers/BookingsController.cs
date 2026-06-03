using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using EventEase;
using EventEase.Models;

namespace EventEase.Controllers
{
    public class BookingsController : Controller
    {
        private readonly ApplicationDBContext _context;

        public BookingsController(ApplicationDBContext context)
        {
            _context = context;
        }

        // GET: Bookings
        public async Task<IActionResult> Index(
            string searchBookingId,
            string searchEventName,
            string searchVenueName,
            int? searchEventTypeId,
            DateTime? startDateFrom,
            DateTime? startDateTo,
            bool? venueAvailable)
        {
            ViewData["SearchBookingId"] = searchBookingId;
            ViewData["SearchEventName"] = searchEventName;
            ViewData["SearchVenueName"] = searchVenueName;
            ViewData["SearchEventTypeId"] = searchEventTypeId;
            ViewData["StartDateFrom"] = startDateFrom?.ToString("yyyy-MM-dd");
            ViewData["StartDateTo"] = startDateTo?.ToString("yyyy-MM-dd");
            ViewData["VenueAvailable"] = venueAvailable;

            // Populate EventType dropdown
            ViewData["EventTypes"] = new SelectList(
                await _context.EventTypes.OrderBy(e => e.Name).ToListAsync(),
                "EventTypeId", "Name", searchEventTypeId);

            var bookings = _context.Bookings
                .Include(b => b.Event).ThenInclude(e => e.EventType)
                .Include(b => b.Venue)
                .AsQueryable();

            // Filter by Booking ID
            if (!string.IsNullOrEmpty(searchBookingId) && int.TryParse(searchBookingId, out int bookingId))
                bookings = bookings.Where(b => b.BookingId == bookingId);

            // Filter by Event Name
            if (!string.IsNullOrEmpty(searchEventName))
                bookings = bookings.Where(b => b.Event.Name.Contains(searchEventName));

            // Filter by Venue Name
            if (!string.IsNullOrEmpty(searchVenueName))
                bookings = bookings.Where(b => b.Venue.Name.Contains(searchVenueName));

            // Filter by Event Type
            if (searchEventTypeId.HasValue)
                bookings = bookings.Where(b => b.Event.EventTypeId == searchEventTypeId.Value);

            // Filter by Date Range (based on Event StartDate)
            if (startDateFrom.HasValue)
                bookings = bookings.Where(b => b.Event.StartDate.Date >= startDateFrom.Value.Date);

            if (startDateTo.HasValue)
                bookings = bookings.Where(b => b.Event.StartDate.Date <= startDateTo.Value.Date);

            // Filter by Venue Availability
            // A venue is "available" if it has no OTHER bookings on the same date
            if (venueAvailable.HasValue && venueAvailable.Value)
            {
                bookings = bookings.Where(b =>
                    !_context.Bookings.Any(other =>
                        other.VenueId == b.VenueId &&
                        other.BookingDate.Date == b.BookingDate.Date &&
                        other.BookingId != b.BookingId));
            }

            var viewModel = await bookings.Select(b => new BookingViewModel
            {
                BookingId = b.BookingId,
                BookingDate = b.BookingDate,
                Status = b.Status,
                EventName = b.Event.Name,
                EventStartDate = b.Event.StartDate,
                EventEndDate = b.Event.EndDate,
                EventDescription = b.Event.Description,
                EventTypeName = b.Event.EventType != null ? b.Event.EventType.Name : "N/A",
                VenueName = b.Venue.Name,
                VenueAddress = b.Venue.Address,
                VenueCapacity = b.Venue.Capacity,
                VenueImage = b.Venue.Image,
                VenueAvailable = !_context.Bookings.Any(other =>
                    other.VenueId == b.VenueId &&
                    other.BookingDate.Date == b.BookingDate.Date &&
                    other.BookingId != b.BookingId)
            }).ToListAsync();

            return View(viewModel);
        }

        // GET: Bookings/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var booking = await _context.Bookings
                .Include(b => b.Event)
                .Include(b => b.Venue)
                .FirstOrDefaultAsync(m => m.BookingId == id);
            if (booking == null)
            {
                return NotFound();
            }

            return View(booking);
        }

        // GET: Bookings/Create
        public IActionResult Create()
        {
            ViewData["EventId"] = new SelectList(_context.Events, "EventId", "Name");
            ViewData["VenueId"] = new SelectList(_context.Venues, "VanueId", "Name");
            return View();
        }

        // POST: Bookings/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("BookingId,EventId,VenueId,BookingDate,Status")] Booking booking)
        {
            ModelState.Remove("Event");
            ModelState.Remove("Venue");

            if (ModelState.IsValid)
            {
                // Check for double booking: same venue on the same date
                bool isDuplicate = await _context.Bookings.AnyAsync(b =>
                    b.VenueId == booking.VenueId &&
                    b.BookingDate.Date == booking.BookingDate.Date &&
                    b.BookingId != booking.BookingId);

                if (isDuplicate)
                {
                    TempData["Error"] = "This venue is already booked for the selected date. Please choose a different date or venue.";
                    ViewData["EventId"] = new SelectList(_context.Events, "EventId", "Name", booking.EventId);
                    ViewData["VenueId"] = new SelectList(_context.Venues, "VanueId", "Name", booking.VenueId);
                    return View(booking);
                }

                _context.Add(booking);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Booking created successfully.";
                return RedirectToAction(nameof(Index));
            }

            ViewData["EventId"] = new SelectList(_context.Events, "EventId", "Name", booking.EventId);
            ViewData["VenueId"] = new SelectList(_context.Venues, "VanueId", "Name", booking.VenueId);
            return View(booking);
        }

        // GET: Bookings/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var booking = await _context.Bookings.FindAsync(id);
            if (booking == null)
            {
                return NotFound();
            }
            ViewData["EventId"] = new SelectList(_context.Events, "EventId", "Name", booking.EventId);
            ViewData["VenueId"] = new SelectList(_context.Venues, "VanueId", "Name", booking.VenueId);
            return View(booking);
        }

        // POST: Bookings/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("BookingId,EventId,VenueId,BookingDate,Status")] Booking booking)
        {
            ModelState.Remove("Event");
            ModelState.Remove("Venue");

            if (id != booking.BookingId) return NotFound();

            if (ModelState.IsValid)
            {
                // Check for double booking, excluding current booking
                bool isDuplicate = await _context.Bookings.AnyAsync(b =>
                    b.VenueId == booking.VenueId &&
                    b.BookingDate.Date == booking.BookingDate.Date &&
                    b.BookingId != booking.BookingId);

                if (isDuplicate)
                {
                    TempData["Error"] = "This venue is already booked for the selected date. Please choose a different date or venue.";
                    ViewData["EventId"] = new SelectList(_context.Events, "EventId", "Name", booking.EventId);
                    ViewData["VenueId"] = new SelectList(_context.Venues, "VanueId", "Name", booking.VenueId);
                    return View(booking);
                }

                try
                {
                    _context.Update(booking);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = "Booking updated successfully.";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!BookingExists(booking.BookingId)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }

            ViewData["EventId"] = new SelectList(_context.Events, "EventId", "Name", booking.EventId);
            ViewData["VenueId"] = new SelectList(_context.Venues, "VanueId", "Name", booking.VenueId);
            return View(booking);
        }

        // GET: Bookings/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var booking = await _context.Bookings
                .Include(b => b.Event)
                .Include(b => b.Venue)
                .FirstOrDefaultAsync(m => m.BookingId == id);

            if (booking == null)
            {
                return NotFound();
            }

            return View(booking);
        }

        // POST: Bookings/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var booking = await _context.Bookings.FindAsync(id);
            if (booking != null)
            {
                _context.Bookings.Remove(booking);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Booking deleted successfully.";
            }
            return RedirectToAction(nameof(Index));
        }

        private bool BookingExists(int id)
        {
            return _context.Bookings.Any(e => e.BookingId == id);
        }
    }
}
