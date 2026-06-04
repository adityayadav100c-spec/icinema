using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using ICinema.Web.Models;
using Microsoft.AspNetCore.Hosting;

namespace ICinema.Web.Services;

public class MovieService : IMovieService
{
    private readonly string _filePath;
    private List<Movie> _movies = new();

    public MovieService(IWebHostEnvironment env)
    {
        _filePath = Path.Combine(env.ContentRootPath, "movies.json");
        LoadMovies();
    }

    private void LoadMovies()
    {
        if (File.Exists(_filePath))
        {
            var json = File.ReadAllText(_filePath);
            _movies = JsonSerializer.Deserialize<List<Movie>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new List<Movie>();
        }
        else
        {
            // Seed data
            _movies = new List<Movie>
            {
                new Movie
                {
                    Id = "1",
                    Title = "Midnight Noir",
                    Description = "A suspense-filled thriller about a reporter chasing a city-wide conspiracy.",
                    Genre = "Thriller",
                    Category = "Premiere",
                    ReleaseYear = 2025,
                    Rating = 8.2,
                    PosterUrl = "https://via.placeholder.com/600x340?text=Midnight+Noir",
                    Duration = 128,
                    Cast = "Ayesha Khan, Raj Singh",
                    IsFeatured = true
                },
                new Movie
                {
                    Id = "2",
                    Title = "Starlight Escape",
                    Description = "A family adventure set aboard a futuristic space ferry escaping a collapsing planet.",
                    Genre = "Adventure",
                    Category = "Family",
                    ReleaseYear = 2024,
                    Rating = 7.8,
                    PosterUrl = "https://via.placeholder.com/600x340?text=Starlight+Escape",
                    Duration = 112,
                    Cast = "Mira Patel, Daniel Chen",
                    IsFeatured = false
                },
                new Movie
                {
                    Id = "3",
                    Title = "Retro Rhythm",
                    Description = "A musical drama that follows a street band through the ups and downs of one unforgettable summer.",
                    Genre = "Musical",
                    Category = "Drama",
                    ReleaseYear = 2023,
                    Rating = 8.9,
                    PosterUrl = "https://via.placeholder.com/600x340?text=Retro+Rhythm",
                    Duration = 104,
                    Cast = "Sara Ali, Ben Kapoor",
                    IsFeatured = true
                },
                new Movie
                {
                    Id = "4",
                    Title = "City of Echoes",
                    Description = "A sci-fi mystery about an urban detective searching for a missing AI companion.",
                    Genre = "Science Fiction",
                    Category = "Mystery",
                    ReleaseYear = 2025,
                    Rating = 7.3,
                    PosterUrl = "https://via.placeholder.com/600x340?text=City+of+Echoes",
                    Duration = 118,
                    Cast = "Noah Desai, Leah Fernandez",
                    IsFeatured = false
                },
                new Movie
                {
                    Id = "5",
                    Title = "Love on Screen",
                    Description = "A romantic comedy about two rival filmmakers who are forced to collaborate on a blockbuster.",
                    Genre = "Romance",
                    Category = "Comedy",
                    ReleaseYear = 2024,
                    Rating = 7.9,
                    PosterUrl = "https://via.placeholder.com/600x340?text=Love+on+Screen",
                    Duration = 115,
                    Cast = "Riya Patel, Ethan Miles",
                    IsFeatured = false
                }
            };
            SaveChanges();
        }
    }

    private void SaveChanges()
    {
        var options = new JsonSerializerOptions { WriteIndented = true };
        var json = JsonSerializer.Serialize(_movies, options);
        File.WriteAllText(_filePath, json);
    }

    public IEnumerable<Movie> GetAll() => _movies.OrderByDescending(x => x.Rating).ThenByDescending(x => x.ReleaseYear);

    public Movie? Get(string id) => _movies.FirstOrDefault(movie => movie.Id == id);

    public IEnumerable<Movie> Get(MovieFilter filter)
    {
        var query = _movies.AsQueryable();

        if (!string.IsNullOrWhiteSpace(filter.SearchTerm))
        {
            var term = filter.SearchTerm.Trim();
            query = query.Where(m => m.Title.Contains(term, StringComparison.OrdinalIgnoreCase)
                || (m.Description != null && m.Description.Contains(term, StringComparison.OrdinalIgnoreCase)));
        }

        if (!string.IsNullOrWhiteSpace(filter.Genre))
        {
            query = query.Where(m => m.Genre.Equals(filter.Genre, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(filter.Category))
        {
            query = query.Where(m => m.Category.Equals(filter.Category, StringComparison.OrdinalIgnoreCase));
        }

        if (filter.MinRating.HasValue)
        {
            query = query.Where(m => m.Rating >= filter.MinRating.Value);
        }

        if (filter.ReleaseYear.HasValue)
        {
            query = query.Where(m => m.ReleaseYear == filter.ReleaseYear.Value);
        }

        return query.OrderByDescending(x => x.Rating).ThenByDescending(x => x.ReleaseYear).ToList();
    }

    public IEnumerable<string> GetGenres() => _movies.Select(m => m.Genre).Distinct().OrderBy(x => x);

    public IEnumerable<string> GetCategories() => _movies.Select(m => m.Category).Distinct().OrderBy(x => x);

    public IEnumerable<int> GetReleaseYears() => _movies.Select(m => m.ReleaseYear).Distinct().OrderByDescending(x => x);

    public Movie Create(Movie newMovie)
    {
        newMovie.Id = Guid.NewGuid().ToString();
        _movies.Add(newMovie);
        SaveChanges();
        return newMovie;
    }

    public void Update(string id, Movie updatedMovie)
    {
        var index = _movies.FindIndex(movie => movie.Id == id);
        if (index == -1) return;
        updatedMovie.Id = id;
        _movies[index] = updatedMovie;
        SaveChanges();
    }

    public void Remove(string id)
    {
        var movie = _movies.FirstOrDefault(m => m.Id == id);
        if (movie is not null)
        {
            _movies.Remove(movie);
            SaveChanges();
        }
    }
}
