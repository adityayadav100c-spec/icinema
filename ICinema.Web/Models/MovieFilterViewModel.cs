using System;
using System.Collections.Generic;

namespace ICinema.Web.Models;

public class MovieFilterViewModel
{
    public bool IsAvailable { get; set; } = true;
    public IEnumerable<Movie> Movies { get; set; } = Array.Empty<Movie>();
    public IEnumerable<string> Genres { get; set; } = Array.Empty<string>();
    public IEnumerable<string> Categories { get; set; } = Array.Empty<string>();
    public IEnumerable<int> ReleaseYears { get; set; } = Array.Empty<int>();
    public double[] Ratings { get; set; } = new[] { 0.0, 3.0, 5.0, 7.0, 9.0 };

    public string? SearchTerm { get; set; }
    public string? Genre { get; set; }
    public string? Category { get; set; }
    public double? MinRating { get; set; }
    public int? ReleaseYear { get; set; }
}
