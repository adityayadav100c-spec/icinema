using System;

namespace ICinema.Web.Models;

public interface IStoreDatabaseSettings
{
    string MoviesCollectionName { get; set; }
    string ConnectionString { get; set; }
    string DatabaseName { get; set; }
}

public class StoreDatabaseSettings : IStoreDatabaseSettings
{
    public const string SectionName = "MovieDatabase";

    public string MoviesCollectionName { get; set; } = "Movies";
    public string ConnectionString { get; set; } = "mongodb://localhost:27017";
    public string DatabaseName { get; set; } = "ICinemaDb";
}
