using System.ComponentModel.DataAnnotations;

public class CreateWatchedMovieDto
{
    [Required]
    public string ExternalMovieId {get; set;} = string.Empty;
    public int Rating {get; set;}
    public string? Review {get; set;}
}