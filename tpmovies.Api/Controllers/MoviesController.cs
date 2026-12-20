using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using tpmovies.Data;
using tpmovies.Data.Models;

namespace tpmovies.Api.Controllers;

[ApiController]
[Route("/api/[controller]")]
public class MoviesController : ControllerBase
{
    private readonly AppDbContext _context;

    public MoviesController(AppDbContext context)
    {
        this._context = context;
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetMovie(int id)
    {
        Movie? movie = await this._context.Movies.FindAsync(id);

        if (movie == null) return this.NotFound();

        return this.Ok(movie);
    }
}