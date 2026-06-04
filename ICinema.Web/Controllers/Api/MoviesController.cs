using ICinema.Web.Models;
using ICinema.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace ICinema.Web.Controllers.Api;

[ApiController]
[Route("api/[controller]")]
public class MoviesController : ControllerBase
{
    private readonly IMovieService _movieService;

    public MoviesController(IMovieService movieService)
    {
        _movieService = movieService;
    }

    [HttpGet]
    public ActionResult<IEnumerable<Movie>> Get([FromQuery] string? searchTerm, [FromQuery] string? genre, [FromQuery] string? category, [FromQuery] double? minRating, [FromQuery] int? releaseYear)
    {
        var filter = new MovieFilter
        {
            SearchTerm = searchTerm,
            Genre = genre,
            Category = category,
            MinRating = minRating,
            ReleaseYear = releaseYear
        };

        return Ok(_movieService.Get(filter));
    }

    [HttpGet("{id:length(24)}")]
    public ActionResult<Movie> Get(string id)
    {
        var movie = _movieService.Get(id);
        if (movie is null) return NotFound();
        return Ok(movie);
    }

    [HttpPost]
    public ActionResult<Movie> Create(Movie movie)
    {
        var created = _movieService.Create(movie);
        return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
    }

    [HttpPut("{id:length(24)}")]
    public IActionResult Update(string id, Movie movie)
    {
        var existing = _movieService.Get(id);
        if (existing is null) return NotFound();
        movie.Id = id;
        _movieService.Update(id, movie);
        return NoContent();
    }

    [HttpDelete("{id:length(24)}")]
    public IActionResult Delete(string id)
    {
        var existing = _movieService.Get(id);
        if (existing is null) return NotFound();
        _movieService.Remove(id);
        return NoContent();
    }
}
