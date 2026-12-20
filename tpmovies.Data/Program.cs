using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using tpmovies.Data;
using tpmovies.Data.Models;

using var db = new AppDbContext(new DbContextOptions<AppDbContext>());

// Note: This sample requires the database to be created before running.
Console.WriteLine($"Database path: {db.DbPath}.");

// Create
Console.WriteLine("Inserting a new movie");
db.Add(new Movie { MovieId = 1 });
await db.SaveChangesAsync();

// Read
Console.WriteLine("Querying for a movie");
var movie = await db.Movies
    .OrderBy(m => m.MovieId)
    .FirstAsync();

// Update
Console.WriteLine("Updating the movie and adding a rating and a review");
movie.Rating = 1;
movie.Review = "Pretty good.";
await db.SaveChangesAsync();

// Delete
Console.WriteLine("Delete the blog");
db.Remove(movie);
await db.SaveChangesAsync();