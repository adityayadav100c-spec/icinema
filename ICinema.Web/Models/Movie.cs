using System.ComponentModel.DataAnnotations;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace ICinema.Web.Models;

public class Movie
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }

    [Required]
    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }

    [Required]
    public string Genre { get; set; } = string.Empty;

    [Required]
    public string Category { get; set; } = string.Empty;

    [Range(1900, 2100)]
    [Display(Name = "Release Year")]
    public int ReleaseYear { get; set; }

    [Range(0, 10)]
    public double Rating { get; set; }

    [Display(Name = "Poster URL")]
    public string? PosterUrl { get; set; }

    [Display(Name = "Duration (minutes)")]
    public int Duration { get; set; }

    public string? Cast { get; set; }

    [Display(Name = "Featured")]
    public bool IsFeatured { get; set; }
}
