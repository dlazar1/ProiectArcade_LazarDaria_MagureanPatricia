using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ProiectArcade_LazarDaria_MagureanPatricia.Data;
using ProiectArcade_LazarDaria_MagureanPatricia.Models;

namespace ProiectArcade_LazarDaria_MagureanPatricia.Pages.Prices
{
    public class EditModel : PageModel
    {
        private readonly ProiectArcade_LazarDaria_MagureanPatricia.Data.ProiectArcade_LazarDaria_MagureanPatriciaContext _context;

        public EditModel(ProiectArcade_LazarDaria_MagureanPatricia.Data.ProiectArcade_LazarDaria_MagureanPatriciaContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Price Price { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var price =  await _context.Price.FirstOrDefaultAsync(m => m.ID == id);
            if (price == null)
            {
                return NotFound();
            }
            Price = price;
           ViewData["ActivityID"] = new SelectList(_context.Activity, "ID", "ID");
            return Page();
        }

        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Attach(Price).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!PriceExists(Price.ID))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return RedirectToPage("./Index");
        }

        private bool PriceExists(int id)
        {
            return _context.Price.Any(e => e.ID == id);
        }
    }
}
