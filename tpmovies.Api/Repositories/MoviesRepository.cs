using Microsoft.EntityFrameworkCore;
using tpmovies.Data;
using tpmovies.Data.Models;

namespace tpmovies.Api.Repositories;

public class MoviesRepository: IMoviesRepository
{
    private readonly AppDbContext _context;

    public MoviesRepository(AppDbContext context)
    {
        this._context = context;
    }

    public async Task<Movie?> GetMovieByIdAsync(int id)
    {
        return await this._context.Movies.SingleOrDefaultAsync(m => m.MovieId == id);
    }

    public async Task<Movie> SaveMovieAsync(Movie movie)
    {
        this._context.Movies.Add(movie);
        await _context.SaveChangesAsync();        
        return movie;
    }

    public async Task<Movie> UpdateMovieAsync(Movie movie)
    {
        this._context.Movies.Update(movie);
        await _context.SaveChangesAsync();
        return movie;
    }

    public async Task DeleteMovieAsync(int id)
    {
        await this._context.Movies.Where(m => m.MovieId == id).ExecuteDeleteAsync();
    }
}