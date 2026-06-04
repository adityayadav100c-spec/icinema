using System;
using System.IO;
using ICinema.Web.Models;
using ICinema.Web.Services;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ICinema.Web.Controllers;

public class MoviesController : Controller
{
    private readonly IMovieService _movieService;
    private readonly IWebHostEnvironment _env;

    public MoviesController(IMovieService movieService, IWebHostEnvironment env)
    {
        _movieService = movieService;
        _env = env;
    }

    public IActionResult Index()
    {
        var movies = _movieService.GetAll();
        return View(movies);
    }

    public IActionResult Details(string id)
    {
        var movie = _movieService.Get(id);
        if (movie is null) return NotFound();
        return View(movie);
    }

    public IActionResult Create() => View(new Movie { ReleaseYear = DateTime.Now.Year, Rating = 7.5, Duration = 120 });

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(Movie movie, IFormFile? posterFile)
    {
        if (!ModelState.IsValid) return View(movie);
        
        if (posterFile != null && posterFile.Length > 0)
        {
            string uploadsFolder = Path.Combine(_env.WebRootPath, "images", "posters");
            if (!Directory.Exists(uploadsFolder)) Directory.CreateDirectory(uploadsFolder);
            
            string fileName = Path.GetFileName(posterFile.FileName);
            string uniqueFileName = Guid.NewGuid().ToString() + "_" + fileName;
            string filePath = Path.Combine(uploadsFolder, uniqueFileName);
            
            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                posterFile.CopyTo(fileStream);
            }
            
            movie.PosterUrl = "/images/posters/" + uniqueFileName;
        }
        else if (!string.IsNullOrWhiteSpace(movie.PosterUrl) && !movie.PosterUrl.StartsWith("http", StringComparison.OrdinalIgnoreCase) && !movie.PosterUrl.StartsWith("/"))
        {
            movie.PosterUrl = "https://" + movie.PosterUrl;
        }

        _movieService.Create(movie);
        return RedirectToAction(nameof(Index));
    }

    public IActionResult Edit(string id)
    {
        var movie = _movieService.Get(id);
        if (movie is null) return NotFound();
        return View(movie);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(string id, Movie movie, IFormFile? posterFile)
    {
        if (!ModelState.IsValid) return View(movie);
        var existing = _movieService.Get(id);
        if (existing is null) return NotFound();
        movie.Id = id;
        
        if (posterFile != null && posterFile.Length > 0)
        {
            string uploadsFolder = Path.Combine(_env.WebRootPath, "images", "posters");
            if (!Directory.Exists(uploadsFolder)) Directory.CreateDirectory(uploadsFolder);
            
            string fileName = Path.GetFileName(posterFile.FileName);
            string uniqueFileName = Guid.NewGuid().ToString() + "_" + fileName;
            string filePath = Path.Combine(uploadsFolder, uniqueFileName);
            
            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                posterFile.CopyTo(fileStream);
            }
            
            movie.PosterUrl = "/images/posters/" + uniqueFileName;
        }
        else if (string.IsNullOrWhiteSpace(movie.PosterUrl))
        {
            // Keep existing poster if new one is empty
            movie.PosterUrl = existing.PosterUrl;
        }
        else if (!string.IsNullOrWhiteSpace(movie.PosterUrl) && !movie.PosterUrl.StartsWith("http", StringComparison.OrdinalIgnoreCase) && !movie.PosterUrl.StartsWith("/"))
        {
            movie.PosterUrl = "https://" + movie.PosterUrl;
        }

        _movieService.Update(id, movie);
        return RedirectToAction(nameof(Index));
    }

    public IActionResult Delete(string id)
    {
        var movie = _movieService.Get(id);
        if (movie is null) return NotFound();
        return View(movie);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public IActionResult DeleteConfirmed(string id)
    {
        _movieService.Remove(id);
        return RedirectToAction(nameof(Index));
    }
}
