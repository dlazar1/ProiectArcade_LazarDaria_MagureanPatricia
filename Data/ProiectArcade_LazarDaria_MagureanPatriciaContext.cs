using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ProiectArcade_LazarDaria_MagureanPatricia.Models;

namespace ProiectArcade_LazarDaria_MagureanPatricia.Data
{
    public class ProiectArcade_LazarDaria_MagureanPatriciaContext : DbContext
    {
        public ProiectArcade_LazarDaria_MagureanPatriciaContext (DbContextOptions<ProiectArcade_LazarDaria_MagureanPatriciaContext> options)
            : base(options)
        {
        }

        public DbSet<Activity> Activity { get; set; }
        public DbSet<Resource> Resource { get; set; }


    }
}
