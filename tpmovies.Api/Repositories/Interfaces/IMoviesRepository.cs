using tpmovies.Data.Models;

public interface IMoviesRepository
{
    public Task<Movie?> GetMovieByIdAsync(int id);
    public Task<Movie> SaveMovieAsync(Movie movie);
}