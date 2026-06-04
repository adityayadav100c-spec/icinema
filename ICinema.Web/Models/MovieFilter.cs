namespace ICinema.Web.Models;

public class MovieFilter
{
    public string? SearchTerm { get; set; }
    public string? Genre { get; set; }
    public string? Category { get; set; }
    public double? MinRating { get; set; }
    public int? ReleaseYear { get; set; }
}
