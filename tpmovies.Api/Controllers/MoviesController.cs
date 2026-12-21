using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using tpmovies.Api.DTOs;
using tpmovies.Data;
using tpmovies.Data.Models;

namespace tpmovies.Api.Controllers;

[ApiController]
[Route("/api/[controller]")]
public class MoviesController : ControllerBase
{
    private readonly IMoviesRepository _moviesRepository;

    public MoviesController(IMoviesRepository moviesRepository)
    {
        this._moviesRepository = moviesRepository;
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<MovieDto>> GetMovie(int id)
    {
        Movie? movieEntity = await this._moviesRepository.GetMovieByIdAsync(id);

        if (movieEntity == null) return NotFound();

        var responseDto = new MovieDto
        {
            MovieId = movieEntity.MovieId,
            ExternalMovieId = movieEntity.ExternalMovieId,
            Rating = movieEntity.Rating,
            Review = movieEntity.Review
        };

        return Ok(responseDto);
    }

    [HttpPost]
    public async Task<ActionResult<MovieDto>> AddMovie(CreateMovieDto movie)
    {
        var movieEntity = new Movie
        {
            ExternalMovieId = movie.ExternalMovieId,
            Rating = movie.Rating,
            Review = movie.Review
        };

        try
        {
            Movie createdMovie = await _moviesRepository.SaveMovieAsync(movieEntity);

            return CreatedAtAction(
                nameof(GetMovie),
                new { id = createdMovie.MovieId },
                new { id = createdMovie.MovieId });
        }
        catch (DbUpdateException)
        {
            return Conflict("A movie with this ExternalMovieId already exists.");
        }
    }
}