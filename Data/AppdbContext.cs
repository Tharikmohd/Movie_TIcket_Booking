using Microsoft.EntityFrameworkCore;
using TicketBooking.Models;

namespace TicketBooking.Data
{
    public class AppdbContext : DbContext
    {
        public AppdbContext(DbContextOptions<AppdbContext> options) : base(options)
        {
        }

        public DbSet<Movies> movies { get; set; }
    }
}
