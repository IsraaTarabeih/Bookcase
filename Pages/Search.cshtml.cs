using Bookcase.Application;
using Bookcase.Domain.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Bookcase.Pages
{
    public class SearchModel : PageModel
    {
        private readonly BookSearchService _service; // Application-logik för sök/sortering

        public SearchModel(BookSearchService service)
        {
            _service = service;
        }

        // Filter/sort-parametrar som bindas från query string (GET)
        [BindProperty(SupportsGet = true)] public string? Title { get; set; }
        [BindProperty(SupportsGet = true)] public string? Author { get; set; }
        [BindProperty(SupportsGet = true)] public string? Genre { get; set; }
        [BindProperty(SupportsGet = true)] public string Sort { get; set; } = "title";



        public IReadOnlyList<Book>? Results { get; private set; } // Resultat till vyn
        public IReadOnlyList<string> GenreOptions { get; private set; } = []; // Dropdown-data till vyn

        public void OnGet()
        {
            // Skapar dropdown-lista med unika genrer
            GenreOptions = _service.Search(null, null, null, "title")
                .Select(b => b.Genre)
                .Where(g => !string.IsNullOrWhiteSpace(g))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(g => g)
                .ToList();


            // Visa inga resultat innan användaren sökt något
            if (Title is null && Author is null && Genre is null)
                return;

            // Kör sökningen med de angivna parametrarna och sorteringen
            Results = _service.Search(Title, Author, Genre, Sort);
        }
    }
}