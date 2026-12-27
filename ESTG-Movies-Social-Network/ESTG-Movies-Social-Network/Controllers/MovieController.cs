using ESTG_Movies_Social_Network.Models;
using ESTG_Movies_Social_Network.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ESTG_Movies_Social_Network.Controllers;

public class MovieController : Controller
{
    private readonly MoviesSocialNetworkDbContext dbContext;
    private readonly TmdbService tmdb;

    public MovieController(MoviesSocialNetworkDbContext dbContext, TmdbService tmdb)
    {
        this.dbContext = dbContext;
        this.tmdb = tmdb;
    }

    [HttpGet]
    public async Task<IActionResult> IndexMovies()
    {
        var results = await Task.WhenAll(
            tmdb.GetMoviesAsync("movie/now_playing"),
            tmdb.GetMoviesAsync("movie/popular"),
            tmdb.GetMoviesAsync("movie/top_rated"),
            tmdb.GetMoviesAsync("movie/upcoming"));

        ViewData["NowPlayingMovies"] = results[0];
        ViewData["PopularMovies"] = results[1];
        ViewData["TopRatedMovies"] = results[2];
        ViewData["UpcomingMovies"] = results[3];

        var ids = results.SelectMany(m => m).Select(m => m.id).Distinct().ToList();
        var ratings = await dbContext.Comments
            .AsNoTracking()
            .Where(c => c.TmdbMovieId.HasValue && ids.Contains(c.TmdbMovieId.Value) && c.Rating.HasValue)
            .GroupBy(c => c.TmdbMovieId!.Value)
            .Select(g => new { Id = g.Key, Average = g.Average(c => (double?)c.Rating) })
            .ToDictionaryAsync(r => r.Id, r => r.Average);

        ViewData["AvgRatings"] = ratings.ToDictionary(
            r => r.Key, r => r.Value.HasValue ? (double?)Math.Round(r.Value.Value, 2) : null);

        if (results.All(r => r.Count == 0))
        {
            ViewData["MovieMessage"] = "Movies could not be loaded. Check the TMDb configuration and connection.";
        }

        return View("IndexMovies");
    }

    [HttpGet]
    public async Task<IActionResult> SearchMovies(string? query)
    {
        if (string.IsNullOrWhiteSpace(query))
        {
            return RedirectToAction(nameof(IndexMovies));
        }

        var movies = await tmdb.GetMoviesAsync("search/movie", query.Trim());
        ViewData["SearchMovies"] = movies;
        ViewData["SearchQuery"] = query.Trim();
        return View("SearchMovies", movies);
    }
}
