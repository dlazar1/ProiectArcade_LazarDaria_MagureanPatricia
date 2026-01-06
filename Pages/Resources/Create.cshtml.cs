using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using ProiectArcade_LazarDaria_MagureanPatricia.Data;
using ProiectArcade_LazarDaria_MagureanPatricia.Models;
using Microsoft.AspNetCore.Authorization;

namespace ProiectArcade_LazarDaria_MagureanPatricia.Pages.Resources
{
    [Authorize(Roles = "Admin")]
    public class CreateModel : PageModel
    {
        private readonly ProiectArcade_LazarDaria_MagureanPatriciaContext _context;

        public CreateModel(ProiectArcade_LazarDaria_MagureanPatriciaContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Resource Resource { get; set; }

        public void OnGet()
        {
            ViewData["ActivityID"] =
                new SelectList(_context.Activity, "ID", "Name");
        }

        public IActionResult OnPost()
        {
            _context.Resource.Add(Resource);
            _context.SaveChanges();
            return RedirectToPage("Index");
        }
    }
}
