using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using tpmovies.Api.DTOs;
using tpmovies.Data.Models;

namespace tpmovies.Api.Controllers;

[ApiController]
[Route("/api/[controller]")]
public class WatchedController : ControllerBase
{
    private readonly IWatchedMoviesRepository _watchedMoviesRepository;

    public WatchedController(IWatchedMoviesRepository watchedMoviesRepository)
    {
        this._watchedMoviesRepository = watchedMoviesRepository;
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<WatchedMovieDto>> GetWatchedMovie(int id)
    {
        WatchedMovie? watchedMovieEntity = await this._watchedMoviesRepository.GetWatchedMovieByIdAsync(id);

        if (watchedMovieEntity == null) return NotFound();

        var responseDto = new WatchedMovieDto
        {
            WatchedMovieId = watchedMovieEntity.WatchedMovieId,
            ExternalMovieId = watchedMovieEntity.ExternalMovieId,
            Rating = watchedMovieEntity.Rating,
            Review = watchedMovieEntity.Review
        };

        return Ok(responseDto);
    }

    [HttpPost]
    public async Task<ActionResult<WatchedMovieDto>> AddWatchedMovie(CreateWatchedMovieDto watchedMovie)
    {
        var watchedMovieEntity = new WatchedMovie
        {
            ExternalMovieId = watchedMovie.ExternalMovieId,
            Rating = watchedMovie.Rating,
            Review = watchedMovie.Review
        };

        try
        {
            WatchedMovie createdWatchedMovie = await this._watchedMoviesRepository.SaveWatchedMovieAsync(watchedMovieEntity);

            return CreatedAtAction(
                nameof(GetWatchedMovie),
                new { id = createdWatchedMovie.WatchedMovieId },
                new { id = createdWatchedMovie.WatchedMovieId });
        }
        catch (DbUpdateException)
        {
            return Conflict("A watched movie with this ExternalMovieId already exists.");
        }
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<WatchedMovieDto>> UpdateWatchedMovie(int id, UpdateWatchedMovieDto watchedMovie)
    {
        WatchedMovie? watchedMovieEntity = await this._watchedMoviesRepository.GetWatchedMovieByIdAsync(id);
        if (watchedMovieEntity == null) return NotFound();
        watchedMovieEntity.Rating = watchedMovie.Rating ?? watchedMovieEntity.Rating;
        watchedMovieEntity.Review = watchedMovie.Review ?? watchedMovieEntity.Review;
        await this._watchedMoviesRepository.UpdateWatchedMovieAsync(watchedMovieEntity);

        return Ok(new WatchedMovieDto
        {
            WatchedMovieId = watchedMovieEntity.WatchedMovieId,
            ExternalMovieId = watchedMovieEntity.ExternalMovieId,
            Rating = watchedMovieEntity.Rating,
            Review = watchedMovieEntity.Review
        });
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteWatchedMovie(int id)
    {
        await this._watchedMoviesRepository.DeleteWatchedMovieAsync(id);
        return NoContent();
    }
}