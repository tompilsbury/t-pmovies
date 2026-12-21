using tpmovies.Data.Models;

public interface IMoviesRepository
{
    public Task<Movie?> GetMovieByIdAsync(int id);
    public Task<Movie> SaveMovieAsync(Movie movie);
    public Task<Movie> UpdateMovieAsync(Movie movie);
    public Task DeleteMovieAsync(int id);
}