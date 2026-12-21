using Microsoft.EntityFrameworkCore;
using tpmovies.Data.Models;

public class AppDbContext : DbContext
{
    public DbSet<WatchedMovie> WatchedMovies { get; set; }

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<WatchedMovie>()
            .HasIndex(m => m.ExternalMovieId)
            .IsUnique();
    }
}