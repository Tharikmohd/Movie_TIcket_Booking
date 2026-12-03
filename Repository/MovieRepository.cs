using Microsoft.EntityFrameworkCore;
using TicketBooking.Data;
using TicketBooking.Interface;
using TicketBooking.Models;

namespace TicketBooking.Repository
{
    public class MovieRepository : IMovieRepository
    {
        private readonly AppdbContext appdb;
        public MovieRepository(AppdbContext dbcontext)
        {
            appdb = dbcontext;
        }

        public async Task AddAsync(Movies movies)
        {
            await appdb.movies.AddAsync(movies);
            await appdb.SaveChangesAsync();
        }


        public async Task DeleteAsync(int id)
        {
            var movie = await appdb.movies.FindAsync(id);
            if (movie != null)
            {
                appdb.movies.Remove(movie);
                await appdb.SaveChangesAsync();

            }
        }
            

        public async Task<List<Movies>> GetAllAsync()
        {
            return await appdb.movies.ToListAsync();
        }

        public async Task<Movies?> GetByIdAsync(int id)
        {
            return await appdb.movies.FirstOrDefaultAsync(m => m.Id == id);

        }

        public async Task UpdateAsync(Movies movies)
        {
            await appdb.SaveChangesAsync();
        }
    }
}
