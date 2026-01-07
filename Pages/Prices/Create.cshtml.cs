using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using ProiectArcade_LazarDaria_MagureanPatricia.Data;
using ProiectArcade_LazarDaria_MagureanPatricia.Models;

namespace ProiectArcade_LazarDaria_MagureanPatricia.Pages.Prices
{
    public class CreateModel : PageModel
    {
        private readonly ProiectArcade_LazarDaria_MagureanPatriciaContext _context;

        public CreateModel(ProiectArcade_LazarDaria_MagureanPatriciaContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Price Price { get; set; } = new Price();

        public IActionResult OnGet()
        {
            ViewData["ActivityID"] =
      new SelectList(_context.Activity, "ID", "Name");

            return Page();
        }

        public IActionResult OnPost()
        {
            ViewData["ActivityID"] =
    new SelectList(_context.Activity, "ID", "Name");


            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Price.Add(Price);
            _context.SaveChanges();

            return RedirectToPage("./Index");
        }
    }
}
