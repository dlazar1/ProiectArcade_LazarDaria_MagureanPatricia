using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ProiectArcade_LazarDaria_MagureanPatricia.Data;
using ProiectArcade_LazarDaria_MagureanPatricia.Models;
using Microsoft.AspNetCore.Authorization;

namespace ProiectArcade_LazarDaria_MagureanPatricia.Pages.Resources
{
    [Authorize(Roles = "Admin")]
    public class EditModel : PageModel
    {
        private readonly ProiectArcade_LazarDaria_MagureanPatriciaContext _context;

        public EditModel(ProiectArcade_LazarDaria_MagureanPatriciaContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Resource Resource { get; set; }

        public IActionResult OnGet(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            Resource = _context.Resource.FirstOrDefault(r => r.ID == id);

            if (Resource == null)
            {
                return NotFound();
            }

            ViewData["ActivityID"] = new SelectList(_context.Activity, "ID", "Name");
            return Page();
        }

        public IActionResult OnPost()
        {
            _context.Attach(Resource).State = EntityState.Modified;
            _context.SaveChanges();

            return RedirectToPage("./Index");
        }
    }
}
