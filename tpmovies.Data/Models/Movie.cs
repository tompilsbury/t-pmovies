namespace tpmovies.Data.Models;

public class Movie
{
    public int MovieId { get; set; }
    public string ExternalMovieId {get; set;} = string.Empty;
    public int? Rating { get; set; }
    public string? Review { get; set; }
}