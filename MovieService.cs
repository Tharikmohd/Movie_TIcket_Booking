using TicketBooking.Interface;
using TicketBooking.Models;

namespace TicketBooking
{
    public class MovieService : IMovieService
    {
        private readonly IMovieRepository movierepo;
        public MovieService(IMovieRepository repo)
        {
            movierepo = repo;
        }
        public async Task<bool> CreateMovieAsync(Movies movie)
        {
            if (string.IsNullOrWhiteSpace(movie.Name))
                return false;

            await movierepo.AddAsync(movie);
            return true;
        }

        public async Task<bool> DeleteMovieAsync(int id)
        {
            var movie = await movierepo.GetByIdAsync(id);
            if (movie == null)
                return false;
            await movierepo.DeleteAsync(id);
            return true;
        }

        public async Task<List<Movies>> GetAllAsync()
        {
            return await movierepo.GetAllAsync();
        }

        public async Task<Movies?> GetMovieByIdAsync(int id)
        {
            return await movierepo.GetByIdAsync(id);
        }

        public async Task<bool> UpdateMovieAsync(Movies movies)
        {
            var existingmovie = await movierepo.GetByIdAsync(movies.Id);

            if (existingmovie == null)
                return false;

            if (string.IsNullOrWhiteSpace(movies.Name))
                return false;
            existingmovie.Name = movies.Name;
            existingmovie.Description = movies.Description;
            existingmovie.Director = movies.Director;
            existingmovie.Genre = movies.Genre;
            existingmovie.AvailableSeats = movies.AvailableSeats;
            existingmovie.Price = movies.Price;
            existingmovie.ReleaseDate = movies.ReleaseDate;
            existingmovie.ShowTime = movies.ShowTime;

            await movierepo.UpdateAsync(existingmovie);

            return true;
        }
    }
}
