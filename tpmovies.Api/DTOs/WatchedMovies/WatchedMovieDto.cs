namespace tpmovies.Api.DTOs;

public class WatchedMovieDto
{
    public int WatchedMovieId { get; set; }
    public string ExternalMovieId { get; set; } = string.Empty;
    public int? Rating { get; set; }
    public string? Review { get; set; }
}