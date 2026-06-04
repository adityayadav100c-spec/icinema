using System.Diagnostics;
using ICinema.Web.Models;
using ICinema.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace ICinema.Web.Controllers;

public class HomeController : Controller
{
    private readonly IMovieService _movieService;

    public HomeController(IMovieService movieService)
    {
        _movieService = movieService;
    }

    public IActionResult Index(string? searchTerm, string? genre, string? category, double? minRating, int? releaseYear)
    {
        var filter = new MovieFilter
        {
            SearchTerm = searchTerm,
            Genre = genre,
            Category = category,
            MinRating = minRating,
            ReleaseYear = releaseYear
        };

        var model = new MovieFilterViewModel
        {
            Movies = _movieService.Get(filter),
            Genres = _movieService.GetGenres(),
            Categories = _movieService.GetCategories(),
            ReleaseYears = _movieService.GetReleaseYears(),
            SearchTerm = searchTerm,
            Genre = genre,
            Category = category,
            MinRating = minRating,
            ReleaseYear = releaseYear
        };

        return View(model);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
