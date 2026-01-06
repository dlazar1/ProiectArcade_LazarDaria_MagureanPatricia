using System;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using ProiectArcade_LazarDaria_MagureanPatricia.Data;
using ProiectArcade_LazarDaria_MagureanPatricia.Models;

namespace ProiectArcade_LazarDaria_MagureanPatricia.Pages.Reservations
{
    public class CreateModel : PageModel
    {
        private readonly ProiectArcade_LazarDaria_MagureanPatriciaContext _context;

        public CreateModel(ProiectArcade_LazarDaria_MagureanPatriciaContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Reservation Reservation { get; set; } = default!;

        public IActionResult OnGet()
        {
            ViewData["ResourceID"] =
                new SelectList(_context.Resource, "ID", "Code");
            return Page();
        }

        public IActionResult OnPost()
        {
            ViewData["ResourceID"] =
                new SelectList(_context.Resource, "ID", "Code");

            // 1️⃣ Nu în trecut
            if (Reservation.Date < DateTime.Today)
            {
                ModelState.AddModelError("", "You cannot make a reservation in the past.");
                return Page();
            }

            // 2️⃣ Determinare zi
            string dayType =
                Reservation.Date.DayOfWeek == DayOfWeek.Saturday ||
                Reservation.Date.DayOfWeek == DayOfWeek.Sunday
                    ? "Weekend"
                    : "Weekday";

            var schedule = _context.Schedule
                .FirstOrDefault(s => s.DayType == dayType);

            if (schedule == null)
            {
                ModelState.AddModelError("", "Schedule is not defined.");
                return Page();
            }

            var endTime = Reservation.StartTime
                .Add(TimeSpan.FromMinutes(Reservation.DurationMinutes));

            // 3️⃣ Validare program
            if (Reservation.StartTime < schedule.OpenTime ||
                endTime > schedule.CloseTime)
            {
                ModelState.AddModelError("",
                    $"Reservations allowed only between {schedule.OpenTime} and {schedule.CloseTime}");
                return Page();
            }

            // 4️⃣ OVERLAP – CORECT (fără LINQ TimeSpan.Add)
            var sameDayReservations = _context.Reservation
                .Where(r =>
                    r.ResourceID == Reservation.ResourceID &&
                    r.Date == Reservation.Date)
                .ToList();

            foreach (var r in sameDayReservations)
            {
                var existingEnd = r.StartTime
                    .Add(TimeSpan.FromMinutes(r.DurationMinutes));

                bool overlaps =
                    Reservation.StartTime < existingEnd &&
                    endTime > r.StartTime;

                if (overlaps)
                {
                    ModelState.AddModelError("",
                        "This resource is already reserved for the selected time interval.");
                    return Page();
                }
            }

            Reservation.UserEmail = User.Identity.Name;
            _context.Reservation.Add(Reservation);
            _context.SaveChanges();

            return RedirectToPage("./Index");
        }
    }
}
