using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TicketBooking.Interface;
using MovieModel = TicketBooking.Models.Movies;

namespace TicketBooking.Pages.Movie
{
    public class CreateModel : PageModel
    {
        private readonly IMovieService movieservice;
        public CreateModel(IMovieService service)
        {
            movieservice = service;
        }

        [BindProperty]
        public MovieModel movie { get; set; } = new();

        public async Task<IActionResult> OnPostAsync()
        {
            if(!ModelState.IsValid)
            {
                return Page();
            }
            bool result = await movieservice.CreateMovieAsync(movie);
            if(!result)
            {
                ModelState.AddModelError(string.Empty, "Failed to create movie.");
                return Page();
            }

            return RedirectToPage("/Index");
        }
    }
}
