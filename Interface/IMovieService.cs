using TicketBooking.Models;

namespace TicketBooking.Interface
{
    public interface IMovieService
    {
        Task<Movies?> GetMovieByIdAsync(int id);
        Task<bool> CreateMovieAsync(Movies movie);
        Task<bool> UpdateMovieAsync(Movies movies);
        Task<bool> DeleteMovieAsync(int id);
        Task<List<Movies>> GetAllAsync();

    }
}
