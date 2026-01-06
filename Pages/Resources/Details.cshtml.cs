using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ProiectArcade_LazarDaria_MagureanPatricia.Data;
using ProiectArcade_LazarDaria_MagureanPatricia.Models;

namespace ProiectArcade_LazarDaria_MagureanPatricia.Pages.Resources
{
    public class DetailsModel : PageModel
    {
        private readonly ProiectArcade_LazarDaria_MagureanPatriciaContext _context;

        public DetailsModel(ProiectArcade_LazarDaria_MagureanPatriciaContext context)
        {
            _context = context;
        }

        public Resource Resource { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            Resource = await _context.Resource
                .Include(r => r.Activity)
                .FirstOrDefaultAsync(m => m.ID == id);

            if (Resource == null)
            {
                return NotFound();
            }

            return Page();
        }
    }
}
