using Microsoft.EntityFrameworkCore;
using tpmovies.Data.Models;

public class AppDbContext : DbContext
{
    public DbSet<Movie> Movies { get; set; }

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Movie>()
            .HasIndex(m => m.ExternalMovieId)
            .IsUnique();
    }
}