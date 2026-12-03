using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TicketBooking.Interface;
using MovieModel = TicketBooking.Models.Movies;

namespace TicketBooking.Pages.Movie
{
    public class EditModel : PageModel
    {
        private readonly IMovieService movieservice;

        public EditModel(IMovieService service)
        {
            movieservice = service;
        }

        [BindProperty]
        public MovieModel movie { get; set; } = new();

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var data = await movieservice.GetMovieByIdAsync(id);

            if (data == null)
            {
                return NotFound();
            }

            movie = data;

            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int id)
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            movie.Id = id;
            bool result = await movieservice.UpdateMovieAsync(movie);

            if (!result)
            {
                return NotFound();
            }

            return RedirectToPage("/Index");
        }
    }
}