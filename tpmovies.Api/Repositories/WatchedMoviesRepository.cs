using Microsoft.EntityFrameworkCore;
using tpmovies.Data.Models;

namespace tpmovies.Api.Repositories;

public class WatchedMoviesRepository: IWatchedMoviesRepository
{
    private readonly AppDbContext _context;

    public WatchedMoviesRepository(AppDbContext context)
    {
        this._context = context;
    }

    public async Task<WatchedMovie?> GetWatchedMovieByIdAsync(int id)
    {
        return await this._context.WatchedMovies.SingleOrDefaultAsync(w => w.WatchedMovieId == id);
    }

    public async Task<WatchedMovie> SaveWatchedMovieAsync(WatchedMovie watchedMovie)
    {
        this._context.WatchedMovies.Add(watchedMovie);
        await _context.SaveChangesAsync();        
        return watchedMovie;
    }

    public async Task<WatchedMovie> UpdateWatchedMovieAsync(WatchedMovie watchedMovie)
    {
        this._context.WatchedMovies.Update(watchedMovie);
        await _context.SaveChangesAsync();
        return watchedMovie;
    }

    public async Task DeleteWatchedMovieAsync(int id)
    {
        await this._context.WatchedMovies.Where(w => w.WatchedMovieId == id).ExecuteDeleteAsync();
    }
}