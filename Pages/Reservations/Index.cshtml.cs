using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ProiectArcade_LazarDaria_MagureanPatricia.Data;
using ProiectArcade_LazarDaria_MagureanPatricia.Models;

namespace ProiectArcade_LazarDaria_MagureanPatricia.Pages.Reservations
{
    public class IndexModel : PageModel
    {
        private readonly ProiectArcade_LazarDaria_MagureanPatricia.Data.ProiectArcade_LazarDaria_MagureanPatriciaContext _context;

        public IndexModel(ProiectArcade_LazarDaria_MagureanPatricia.Data.ProiectArcade_LazarDaria_MagureanPatriciaContext context)
        {
            _context = context;
        }

        public IList<Reservation> Reservation { get;set; } = default!;

        public async Task OnGetAsync()
        {
            if (User.Identity.Name == "admin@gmail.com")
            {
                Reservation = await _context.Reservation
                    .Include(r => r.Resource)
                    .ToListAsync();
            }
            else
            {
                Reservation = await _context.Reservation
                    .Include(r => r.Resource)
                    .Where(r => r.UserEmail == User.Identity.Name)
                    .ToListAsync();
            }
        }

    }
}
