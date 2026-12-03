using TicketBooking.Models;

namespace TicketBooking.Interface
{
    public interface IMovieRepository
    {
        Task UpdateAsync(Movies movies);
        Task DeleteAsync(int id);
        Task<List<Movies>> GetAllAsync();
        Task<Movies?> GetByIdAsync(int id);
        Task AddAsync(Movies movies);
    }
}
