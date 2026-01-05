using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ProiectArcade_LazarDaria_MagureanPatricia.Data;
using ProiectArcade_LazarDaria_MagureanPatricia.Models;

namespace ProiectArcade_LazarDaria_MagureanPatricia.Pages.Resources
{
    public class IndexModel : PageModel
    {
        private readonly ProiectArcade_LazarDaria_MagureanPatricia.Data.ProiectArcade_LazarDaria_MagureanPatriciaContext _context;

        public IndexModel(ProiectArcade_LazarDaria_MagureanPatricia.Data.ProiectArcade_LazarDaria_MagureanPatriciaContext context)
        {
            _context = context;
        }

        public IList<Resource> Resource { get;set; } = default!;

        public async Task OnGetAsync()
        {
            Resource = await _context.Resource
                .Include(r => r.Activity).ToListAsync();
        }
    }
}
