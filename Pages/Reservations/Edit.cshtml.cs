using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ProiectArcade_LazarDaria_MagureanPatricia.Data;
using ProiectArcade_LazarDaria_MagureanPatricia.Models;

namespace ProiectArcade_LazarDaria_MagureanPatricia.Pages.Reservations
{
    public class EditModel : PageModel
    {
        private readonly ProiectArcade_LazarDaria_MagureanPatriciaContext _context;

        public EditModel(ProiectArcade_LazarDaria_MagureanPatriciaContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Reservation Reservation { get; set; } = default!;

        public IActionResult OnGet(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            Reservation = _context.Reservation
                .FirstOrDefault(r => r.ID == id);

            if (Reservation == null)
            {
                return NotFound();
            }

            ViewData["ResourceID"] = new SelectList(
                _context.Resource,
                "ID",
                "Code",
                Reservation.ResourceID
            );

            return Page();
        }

        public IActionResult OnPost()
        {
            _context.Attach(Reservation).State = EntityState.Modified;
            _context.SaveChanges();

            return RedirectToPage("./Index");
        }
    }
}
