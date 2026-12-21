using tpmovies.Data.Models;

public interface IWatchedMoviesRepository
{
    public Task<WatchedMovie?> GetWatchedMovieByIdAsync(int id);
    public Task<WatchedMovie> SaveWatchedMovieAsync(WatchedMovie movie);
    public Task<WatchedMovie> UpdateWatchedMovieAsync(WatchedMovie movie);
    public Task DeleteWatchedMovieAsync(int id);
}