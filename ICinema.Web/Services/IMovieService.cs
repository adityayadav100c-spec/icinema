using System.Collections.Generic;
using ICinema.Web.Models;

namespace ICinema.Web.Services;

public interface IMovieService
{
    IEnumerable<Movie> GetAll();
    Movie? Get(string id);
    IEnumerable<Movie> Get(MovieFilter filter);
    IEnumerable<string> GetGenres();
    IEnumerable<string> GetCategories();
    IEnumerable<int> GetReleaseYears();
    Movie Create(Movie newMovie);
    void Update(string id, Movie updatedMovie);
    void Remove(string id);
}
