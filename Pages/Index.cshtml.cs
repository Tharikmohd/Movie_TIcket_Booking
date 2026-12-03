using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TicketBooking.Interface;
using MovieModel = TicketBooking.Models.Movies;

namespace TicketBooking.Pages
{
    public class IndexModel : PageModel
    {
        private readonly IMovieService movieservice;
        public IndexModel(IMovieService service)
        {
            movieservice = service;
        }
        public List<MovieModel> movies { get; set; } = new();
        public async Task OnGetAsync()
        {
             movies = await movieservice.GetAllAsync();
        }
    }
}
