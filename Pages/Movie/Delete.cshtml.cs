using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TicketBooking.Interface;
using MovieModel = TicketBooking.Models.Movies;

namespace TicketBooking.Pages.Movie
{
    public class DeleteModel : PageModel
    {
        private readonly IMovieService movieService;

        public DeleteModel(IMovieService service)
        {
            movieService = service;
        }

        public MovieModel? movie { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            movie = await movieService.GetMovieByIdAsync(id);
            if (movie == null)
            {
                return NotFound();
            }

            return Page();

        }

        public async Task<IActionResult> OnPostAsync(int id)
        {
            bool result = await movieService.DeleteMovieAsync(id);
            if (!result)
            {
                return NotFound();
            }

            return RedirectToPage("/Index");
}
    }
}
