using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ProiectArcade_LazarDaria_MagureanPatricia.Models;

namespace ProiectArcade_LazarDaria_MagureanPatricia.Data
{
    public class ProiectArcade_LazarDaria_MagureanPatriciaContext
        : IdentityDbContext
    {
        public ProiectArcade_LazarDaria_MagureanPatriciaContext(
            DbContextOptions<ProiectArcade_LazarDaria_MagureanPatriciaContext> options)
            : base(options)
        {
        }

        public DbSet<Activity> Activity { get; set; }
        public DbSet<Resource> Resource { get; set; }
        public DbSet<Reservation> Reservation { get; set; }
        public DbSet<Schedule> Schedule { get; set; }
        public DbSet<Price> Price { get; set; }
    }
}
