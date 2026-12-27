using ESTG_Movies_Social_Network.Services;
using Microsoft.AspNetCore.Mvc;

namespace ESTG_Movies_Social_Network.Controllers;

public class DiscussionController : Controller
{
    private readonly TmdbService tmdb;

    public DiscussionController(TmdbService tmdb)
    {
        this.tmdb = tmdb;
    }

    [HttpGet]
    public IActionResult Index()
    {
        return View();
    }

    [HttpGet]
    public async Task<IActionResult> SearchMovies(string? query)
    {
        if (string.IsNullOrWhiteSpace(query))
        {
            return RedirectToAction(nameof(Index));
        }

        var movies = await tmdb.GetMoviesAsync("search/movie", query.Trim());
        ViewData["SearchMovies"] = movies;
        return View("Index", movies);
    }
}
